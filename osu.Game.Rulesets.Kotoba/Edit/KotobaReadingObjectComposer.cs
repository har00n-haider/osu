using System;
using System.Collections.Generic;
using osu.Game.Rulesets.Edit;
using osu.Game.Rulesets.Edit.Tools;
using osu.Game.Rulesets.Kotoba.Objects;
using osu.Game.Screens.Edit.Compose.Components;

namespace osu.Game.Rulesets.Kotoba.Edit
{
    public partial class KotobaReadingObjectComposer : HitObjectComposer<KotobaReadingHitObject>
    {
        public KotobaReadingObjectComposer(KotobaRuleset ruleset) : base(ruleset)
        {
        }

        protected override IReadOnlyList<CompositionTool> CompositionTools => new CompositionTool[]
        {
            new KotobaReadingObjectCompositionTool(),
        };

        protected override ComposeBlueprintContainer CreateBlueprintContainer()
        {
            return new KotobaBlueprintContainer(this);
        }
    }
}
