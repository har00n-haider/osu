// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Types;
using osuTK;

namespace osu.Game.Rulesets.Kotoba.Objects
{
    public class KotobaReadingHitObject : HitObject, IHasPosition
    {


        public string CenterCharacter { get; set; } = "あ";
        public string LeftChoice { get; set; } = "a";
        public string RightChoice { get; set; } = "ta";
        public KotobaAction CorrectDirection { get; set; } = KotobaAction.SwipeLeft;

        public override Judgement CreateJudgement() => new Judgement();

        public Vector2 Position { get; set; }

        public float X
        {
            get => Position.X;
            set => Position = new Vector2(value, Y);
        }

        public float Y
        {
            get => Position.Y;
            set => Position = new Vector2(X, value);
        }
    }

    internal class KotobaHit
    {
    }
}
