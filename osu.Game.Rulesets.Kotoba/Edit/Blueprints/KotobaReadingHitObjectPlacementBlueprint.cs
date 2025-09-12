

using osu.Game.Rulesets.Edit;
using osu.Game.Rulesets.Kotoba.Objects;
using osu.Framework.Allocation;
using osu.Game.Screens.Edit;
using osu.Framework.Bindables;
using osu.Framework.Input.Events;
using osuTK.Input;
using osuTK;



namespace osu.Game.Rulesets.Kotoba.Edit.Blueprints
{
    public partial class KotobaReadingHitObjectPlacementBlueprint : HitObjectPlacementBlueprint
    {
        public KotobaReadingHitObjectPlacementBlueprint()
            : base(new KotobaReadingHitObject())
        {
        }

        public new KotobaReadingHitObject HitObject => (KotobaReadingHitObject)base.HitObject;

        [Resolved]
        private KotobaReadingObjectComposer? composer { get; set; }

        [Resolved]
        private EditorClock? editorClock { get; set; }

        private Bindable<bool> limitedDistanceSnap { get; set; } = null!;

        // [BackgroundDependencyLoader]
        // private void load(OsuConfigManager config)
        // {
        //     limitedDistanceSnap = config.GetBindable<bool>(OsuSetting.EditorLimitedDistanceSnap);
        // }

        protected override void LoadComplete()
        {
            base.LoadComplete();
            BeginPlacement();
        }

        protected override void Update()
        {
            base.Update();

            // circlePiece.UpdateFrom(HitObject);
        }

        protected override bool OnMouseDown(MouseDownEvent e)
        {
            if (e.Button == MouseButton.Left)
            {
                EndPlacement(true);
                return true;
            }

            return base.OnMouseDown(e);
        }

        public override SnapResult UpdateTimeAndPosition(Vector2 screenSpacePosition, double fallbackTime)
        {
            var result = new SnapResult(screenSpacePosition, fallbackTime);
            base.UpdateTimeAndPosition(result.ScreenSpacePosition, result.Time ?? fallbackTime);
            HitObject.Position = ToLocalSpace(result.ScreenSpacePosition);
            return result;
        }
    }


}
