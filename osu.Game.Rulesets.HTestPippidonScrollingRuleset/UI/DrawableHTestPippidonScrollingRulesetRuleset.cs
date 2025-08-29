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
using osu.Game.Rulesets.HTestPippidonScrollingRuleset.Objects;
using osu.Game.Rulesets.HTestPippidonScrollingRuleset.Objects.Drawables;
using osu.Game.Rulesets.HTestPippidonScrollingRuleset.Replays;
using osu.Game.Rulesets.UI;
using osu.Game.Rulesets.UI.Scrolling;

namespace osu.Game.Rulesets.HTestPippidonScrollingRuleset.UI
{
    [Cached]
    public partial class DrawableHTestPippidonScrollingRulesetRuleset : DrawableScrollingRuleset<HTestPippidonScrollingRulesetHitObject>
    {
        public DrawableHTestPippidonScrollingRulesetRuleset(HTestPippidonScrollingRulesetRuleset ruleset, IBeatmap beatmap, IReadOnlyList<Mod> mods = null)
            : base(ruleset, beatmap, mods)
        {
            Direction.Value = ScrollingDirection.Left;
            TimeRange.Value = 6000;
        }

        protected override Playfield CreatePlayfield() => new HTestPippidonScrollingRulesetPlayfield();

        protected override ReplayInputHandler CreateReplayInputHandler(Replay replay) => new HTestPippidonScrollingRulesetFramedReplayInputHandler(replay);

        public override DrawableHitObject<HTestPippidonScrollingRulesetHitObject> CreateDrawableRepresentation(HTestPippidonScrollingRulesetHitObject h) => new DrawableHTestPippidonScrollingRulesetHitObject(h);

        protected override PassThroughInputManager CreateInputManager() => new HTestPippidonScrollingRulesetInputManager(Ruleset?.RulesetInfo);
    }
}
