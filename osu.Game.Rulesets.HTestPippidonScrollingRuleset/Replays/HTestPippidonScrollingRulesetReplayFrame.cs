// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.Linq;
using osu.Game.Rulesets.Replays;

namespace osu.Game.Rulesets.HTestPippidonScrollingRuleset.Replays
{
    public class HTestPippidonScrollingRulesetReplayFrame : ReplayFrame
    {
        public List<HTestPippidonScrollingRulesetAction> Actions = new List<HTestPippidonScrollingRulesetAction>();

        public HTestPippidonScrollingRulesetReplayFrame(HTestPippidonScrollingRulesetAction? button = null)
        {
            if (button.HasValue)
                Actions.Add(button.Value);
        }

        public override bool IsEquivalentTo(ReplayFrame other)
            => other is HTestPippidonScrollingRulesetReplayFrame htestpippidonscrollingrulesetFrame && Time == htestpippidonscrollingrulesetFrame.Time && Actions.SequenceEqual(htestpippidonscrollingrulesetFrame.Actions);
    }
}
