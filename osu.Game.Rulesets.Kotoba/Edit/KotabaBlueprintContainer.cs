using System.Collections.Generic;
using osu.Framework.Input.Events;
using osu.Game.Rulesets.Edit;
using osu.Game.Rulesets.Objects;
using osu.Game.Screens.Edit.Compose.Components;
using osuTK;

namespace osu.Game.Rulesets.Kotoba.Edit
{
    public partial class KotobaBlueprintContainer : ComposeBlueprintContainer
    {
        public KotobaBlueprintContainer(HitObjectComposer composer)
            : base(composer)
        {
        }

        protected override bool TryMoveBlueprints(DragEvent e, IList<(SelectionBlueprint<HitObject> blueprint, Vector2[] originalSnapPositions)> blueprints)
        {
            return true;
        }
    }
}
