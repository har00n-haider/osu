
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Rulesets.Osu.Objects;
using osu.Game.Rulesets.Osu.Skinning.Default;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Kotoba.UI
{
    // a copy of C:\Projects\LanguageRythmGame\osu\osu.Game.Rulesets.Osu\Skinning\Default\CirclePiece.cs
    // mainly for the purposes of trying to line up an approach circle with this peice.
    public partial class KotobaCirclePiece : CompositeDrawable
    {
        private readonly CirclePiece circle;
        private readonly RingPiece ring;
        private readonly GlowPiece glow;

        public KotobaCirclePiece()
        {
            Size = OsuHitObject.OBJECT_DIMENSIONS;
            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;

            InternalChildren = new Drawable[]
            {
                glow = new GlowPiece(),
                circle = new CirclePiece(),
                ring = new RingPiece(),
            };
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            var colour = Color4.White;
            glow.Colour = colour;
            circle.Colour = colour;
        }
    }

}
