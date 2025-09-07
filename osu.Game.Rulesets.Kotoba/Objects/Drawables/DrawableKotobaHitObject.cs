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




namespace osu.Game.Rulesets.Kotoba.Objects.Drawables
{
    public partial class DrawableKotobaHitObject : DrawableHitObject<KotobaReadingHitObject>, IKeyBindingHandler<KotobaAction>
    {
        private const double time_preempt = 600;
        private const double time_fadein = 400;

        private KotobaReadingHitObject hitObject;

        private KeyBindingPressEvent<KotobaAction> lastPressedEvent;

        public override bool HandlePositionalInput => true;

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
            AddInternal(new Sprite
            {
                RelativeSizeAxes = Axes.Both,
                Texture = textures.Get("coin"),
            });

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
        }


        public override IEnumerable<HitSampleInfo> GetSamples() => new[]
        {
            new HitSampleInfo(HitSampleInfo.HIT_NORMAL)
        };

        protected override void CheckForResult(bool userTriggered, double timeOffset)
        {
            if (timeOffset >= 0)
            {
                Logger.Log($" Time: {Time.Current / 1000.0:F3}s - Checking result, correct direction {hitObject.CorrectDirection} and last pressed action {lastPressedEvent.Action}");

                if (lastPressedEvent.Action == hitObject.CorrectDirection)
                    ApplyMaxResult();
                else
                    ApplyMinResult();

                // reset the cached input
                lastPressedEvent = new KeyBindingPressEvent<KotobaAction>(new InputState(), KotobaAction.Invalid);
            }
        }

        protected override double InitialLifetimeOffset => time_preempt;

        protected override void UpdateInitialTransforms() => this.FadeInFromZero(time_fadein);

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
            }
        }

        public bool OnPressed(KeyBindingPressEvent<KotobaAction> e)
        {
            Logger.Log($" Time: {Time.Current / 1000.0:F3}s - Input pressed: {e.Action}");

            lastPressedEvent = e;
            return true;

            // switch (e.Action)
            // {
            //     case KotobaAction.SwipeLeft:

            //         Vector2 x = e.MousePosition;

            //         Logger.Log($"SwipeLeft triggered for character: {HitObject.CenterCharacter} at position {x.X}, {x.Y}");
            //         return true;

            //     case KotobaAction.SwipeRight:
            //         Logger.Log($"SwipeRight triggered for character: {HitObject.CenterCharacter}");
            //         return true;
            // }

            // return true;
        }

        public void OnReleased(KeyBindingReleaseEvent<KotobaAction> e)
        {

        }
    }
}
