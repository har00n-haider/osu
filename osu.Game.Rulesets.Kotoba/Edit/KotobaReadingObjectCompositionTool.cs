

using osu.Framework.Graphics;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Edit;
using osu.Game.Rulesets.Edit.Tools;
using osu.Game.Rulesets.Kotoba.Edit.Blueprints;
using osu.Game.Rulesets.Kotoba.Objects;

namespace osu.Game.Rulesets.Kotoba.Edit
{
    public class KotobaReadingObjectCompositionTool : CompositionTool
    {
        public KotobaReadingObjectCompositionTool()
            : base(nameof(KotobaReadingHitObject))
        {
        }

        public override Drawable CreateIcon() => new BeatmapStatisticIcon(BeatmapStatisticsIconType.Circles);

        public override HitObjectPlacementBlueprint CreatePlacementBlueprint() => new KotobaReadingHitObjectPlacementBlueprint();
    }
}
