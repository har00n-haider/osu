// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Game.Audio;
using osu.Game.Rulesets.Objects.Drawables;
using osuTK;
using osuTK.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Framework.Input.Events;
using osu.Framework.Logging;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.States;
using osu.Game.Skinning;
using osu.Game.Rulesets.Osu;
using osu.Game.Rulesets.Osu.Skinning.Default;
using System;
using osu.Game.Rulesets.Kotoba.UI;
using System.Diagnostics;
using osu.Game.Rulesets.Scoring;



namespace osu.Game.Rulesets.Kotoba.Objects.Drawables
{
    public partial class DrawableKotobaHitObject : DrawableHitObject<KotobaReadingHitObject>, IKeyBindingHandler<KotobaAction>
    {
        private const double time_preempt = 600;
        private const double time_fadein = 400;

        // TODO: refactor, delete this in  favour of the HitObject that appears to be cached already
        private KotobaReadingHitObject hitObject;

        private KeyBindingPressEvent<KotobaAction> lastPressedEvent;

        public override bool HandlePositionalInput => true;

        public SkinnableDrawable ApproachCircle { get; private set; } = null!;

        public SkinnableDrawable CirclePiece { get; private set; } = null!;

        public override double LifetimeStart
        {
            get => base.LifetimeStart;
            set
            {
                base.LifetimeStart = value;
                ApproachCircle.LifetimeStart = value;
            }
        }

        public override double LifetimeEnd
        {
            get => base.LifetimeEnd;
            set
            {
                base.LifetimeEnd = value;
                ApproachCircle.LifetimeEnd = value;
            }
        }

        public DrawableKotobaHitObject(KotobaReadingHitObject hitObject)
            : base(hitObject)
        {
            Size = new Vector2(80);

            Origin = Anchor.Centre;
            Position = hitObject.Position;
            this.hitObject = hitObject;
            lastPressedEvent = new KeyBindingPressEvent<KotobaAction>(new InputState(), KotobaAction.Invalid);
        }

        [BackgroundDependencyLoader]
        private void load(TextureStore textures)
        {
            CirclePiece = new SkinnableDrawable(new OsuSkinComponentLookup(OsuSkinComponents.HitCircle), _ => new KotobaCirclePiece())
            {
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
            };

            AddInternal(CirclePiece);

            // center character
            AddInternal(new OsuSpriteText
            {
                Text = hitObject.CenterCharacter,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Font = FontUsage.Default.With(size: 30),
            });

            // Add the left choice text
            AddInternal(new OsuSpriteText
            {
                Text = HitObject.LeftChoice,
                Anchor = Anchor.CentreLeft,
                Origin = Anchor.CentreRight,
                X = -45, // Offset from the center
                Font = FontUsage.Default.With(size: 20),
            });

            // Add the right choice text
            AddInternal(new OsuSpriteText
            {
                Text = HitObject.RightChoice,
                Anchor = Anchor.CentreRight,
                Origin = Anchor.CentreLeft,
                X = 45, // Offset from the center
                Font = FontUsage.Default.With(size: 20),
            });

            // Add the approach circle
            ApproachCircle = new SkinnableDrawable(new OsuSkinComponentLookup(OsuSkinComponents.ApproachCircle), _ => new DefaultApproachCircle())
            {
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                RelativeSizeAxes = Axes.Both,
                Alpha = 0,
                Scale = new Vector2(4),
            };

            AddInternal(ApproachCircle);
        }


        public override IEnumerable<HitSampleInfo> GetSamples() => new[]
        {
            new HitSampleInfo(HitSampleInfo.HIT_NORMAL)
        };

        protected override void CheckForResult(bool userTriggered, double timeOffset)
        {
            Debug.Assert(HitObject.HitWindows != null);

            if (!userTriggered)
            {
                // Auto-fail if the hit window has passed
                if (!HitObject.HitWindows.CanBeHit(timeOffset))
                {
                    ApplyResult(HitResult.Miss);
                    Logger.Log($"Time: {Time.Current / 1000.0:F3}s - failed because no input was given within valid timing window", LoggingTarget.Runtime, LogLevel.Debug);
                    lastPressedEvent = new KeyBindingPressEvent<KotobaAction>(new InputState(), KotobaAction.Invalid);
                    return;
                }
            }

            // Do nothing if there was no valid result
            HitResult result = HitObject.HitWindows.ResultFor(timeOffset);

            // once there has been a valid input for the character, make a decision about the timing
            if (lastPressedEvent.Action != KotobaAction.Invalid && result != HitResult.None)
            {
                bool CorrectDirectionChosen = lastPressedEvent.Action == hitObject.CorrectDirection;
                Logger.Log($"Time: {Time.Current / 1000.0:F3}s - Checking result at offset {timeOffset:F2}ms, result: {result}, direction correct: {CorrectDirectionChosen}", LoggingTarget.Runtime, LogLevel.Debug);
                // take into account the correct direction
                if (CorrectDirectionChosen)
                {
                    ApplyResult(result);
                    // reset the cached input
                    lastPressedEvent = new KeyBindingPressEvent<KotobaAction>(new InputState(), KotobaAction.Invalid);
                }
            }
        }

        protected override double InitialLifetimeOffset => time_preempt;

        protected override void UpdateInitialTransforms()
        {
            base.UpdateInitialTransforms();

            CirclePiece.FadeInFromZero(time_fadein);

            ApproachCircle.FadeTo(0.9f, Math.Min(time_fadein * 2, time_preempt));
            ApproachCircle.ScaleTo(1f, time_preempt);
            ApproachCircle.Expire(true);
        }

        protected override void UpdateStartTimeStateTransforms()
        {
            base.UpdateStartTimeStateTransforms();

            ApproachCircle.FadeOut(50);
        }

        protected override void UpdateHitStateTransforms(ArmedState state)
        {
            switch (state)
            {
                case ArmedState.Hit:
                    this.ScaleTo(5, 1500, Easing.OutQuint).FadeOut(1500, Easing.OutQuint).Expire();
                    break;

                case ArmedState.Miss:
                    const double duration = 1000;

                    this.ScaleTo(0.8f, duration, Easing.OutQuint);
                    this.MoveToOffset(new Vector2(0, 10), duration, Easing.In);
                    this.FadeColour(Color4.Red.Opacity(0.5f), duration / 2, Easing.OutQuint).Then().FadeOut(duration / 2, Easing.InQuint).Expire();
                    break;
                default:
                    ApproachCircle.FadeOut();
                    break;

            }
        }

        public bool OnPressed(KeyBindingPressEvent<KotobaAction> e)
        {
            Logger.Log($" Time: {Time.Current / 1000.0:F3}s - Input pressed: {e.Action}", LoggingTarget.Runtime, LogLevel.Debug);
            lastPressedEvent = e;
            return false;
        }

        public void OnReleased(KeyBindingReleaseEvent<KotobaAction> e)
        {
        }
    }
}
