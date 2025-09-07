// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Input;
using osu.Game.Beatmaps;
using osu.Game.Input.Handlers;
using osu.Game.Replays;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Kotoba.Objects;
using osu.Game.Rulesets.Kotoba.Objects.Drawables;
using osu.Game.Rulesets.Kotoba.Replays;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.Kotoba.UI
{
    [Cached]
    public partial class DrawableKotobaRuleset : DrawableRuleset<KotobaReadingHitObject>
    {
        public DrawableKotobaRuleset(KotobaRuleset ruleset, IBeatmap beatmap, IReadOnlyList<Mod> mods = null)
            : base(ruleset, beatmap, mods)
        {
        }

        public override PlayfieldAdjustmentContainer CreatePlayfieldAdjustmentContainer() => new KotobaPlayfieldAdjustmentContainer();

        protected override Playfield CreatePlayfield() => new KotobaPlayfield();

        protected override ReplayInputHandler CreateReplayInputHandler(Replay replay) => new KotobaFramedReplayInputHandler(replay);

        protected override PassThroughInputManager CreateInputManager() => new KotobaInputManager(Ruleset?.RulesetInfo);

        public override DrawableHitObject<KotobaReadingHitObject> CreateDrawableRepresentation(KotobaReadingHitObject h)
        {
            return new DrawableKotobaHitObject(h);
        }
    }
}
