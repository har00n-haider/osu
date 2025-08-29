// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using osu.Framework.Graphics;
using osu.Framework.Input.Bindings;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Difficulty;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.HTestPippidonScrollingRuleset.Beatmaps;
using osu.Game.Rulesets.HTestPippidonScrollingRuleset.Mods;
using osu.Game.Rulesets.HTestPippidonScrollingRuleset.UI;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.HTestPippidonScrollingRuleset
{
    public class HTestPippidonScrollingRulesetRuleset : Ruleset
    {
        public override string Description => "gather the osu!coins";

        public override DrawableRuleset CreateDrawableRulesetWith(IBeatmap beatmap, IReadOnlyList<Mod> mods = null) => new DrawableHTestPippidonScrollingRulesetRuleset(this, beatmap, mods);

        public override IBeatmapConverter CreateBeatmapConverter(IBeatmap beatmap) => new HTestPippidonScrollingRulesetBeatmapConverter(beatmap, this);

        public override DifficultyCalculator CreateDifficultyCalculator(IWorkingBeatmap beatmap) => new HTestPippidonScrollingRulesetDifficultyCalculator(RulesetInfo, beatmap);

        public override IEnumerable<Mod> GetModsFor(ModType type)
        {
            switch (type)
            {
                case ModType.Automation:
                    return new[] { new HTestPippidonScrollingRulesetModAutoplay() };

                default:
                    return Array.Empty<Mod>();
            }
        }

        public override string ShortName => "htestpippidonscrollingruleset";

        public override IEnumerable<KeyBinding> GetDefaultKeyBindings(int variant = 0) => new[]
        {
            new KeyBinding(InputKey.W, HTestPippidonScrollingRulesetAction.MoveUp),
            new KeyBinding(InputKey.S, HTestPippidonScrollingRulesetAction.MoveDown),
        };

        public override Drawable CreateIcon() => new HTestPippidonScrollingRulesetRulesetIcon(this);

        // Leave this line intact. It will bake the correct version into the ruleset on each build/release.
        public override string RulesetAPIVersionSupported => CURRENT_RULESET_API_VERSION;
    }
}
