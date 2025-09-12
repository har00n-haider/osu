// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using osu.Framework.Graphics;
using osu.Framework.Input.Bindings;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Difficulty;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Kotoba.Beatmaps;
using osu.Game.Rulesets.Kotoba.Mods;
using osu.Game.Rulesets.Kotoba.UI;
using osu.Game.Rulesets.UI;
using osu.Game.Rulesets.Edit;
using osu.Game.Rulesets.Kotoba.Edit;

namespace osu.Game.Rulesets.Kotoba
{
    public class KotobaRuleset : Ruleset
    {
        public override string Description => "Learn Japanese through rhythm!";

        public override DrawableRuleset CreateDrawableRulesetWith(IBeatmap beatmap, IReadOnlyList<Mod> mods = null) =>
            new DrawableKotobaRuleset(this, beatmap, mods);

        public override IBeatmapConverter CreateBeatmapConverter(IBeatmap beatmap) =>
            new KotobaBeatmapConverter(beatmap, this);

        public override DifficultyCalculator CreateDifficultyCalculator(IWorkingBeatmap beatmap) =>
            new KotobaDifficultyCalculator(RulesetInfo, beatmap);

        public override IEnumerable<Mod> GetModsFor(ModType type)
        {
            switch (type)
            {
                case ModType.Automation:
                    return new[] { new KotobaModAutoplay() };
                case ModType.DifficultyReduction:
                case ModType.DifficultyIncrease:
                case ModType.Conversion:
                case ModType.Fun:
                case ModType.System:
                default:
                    return Array.Empty<Mod>();
            }
        }

        public override string ShortName => "kotoba";

        public override IEnumerable<KeyBinding> GetDefaultKeyBindings(int variant = 0) => new[]
        {

            // Seems DVORAK layout might be screwing with these:
            // new KeyBinding(InputKey.O, KotobaAction.SwipeLeft),
            // new KeyBinding(InputKey.U, KotobaAction.SwipeRight),
            new KeyBinding(InputKey.Z, KotobaAction.SwipeRight),
            new KeyBinding(InputKey.X, KotobaAction.SwipeLeft),

            new KeyBinding(InputKey.Left, KotobaAction.SwipeLeft),
            new KeyBinding(InputKey.Right, KotobaAction.SwipeRight),
        };

        public override HitObjectComposer CreateHitObjectComposer() => new KotobaReadingObjectComposer(this);


        public override Drawable CreateIcon() => new KotobaRulesetIcon(this);


        // Leave this line intact. It will bake the correct version into the ruleset on each build/release.
        public override string RulesetAPIVersionSupported => CURRENT_RULESET_API_VERSION;
    }
}
