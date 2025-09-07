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
using osu.Game.Rulesets.EmptyExample.Objects;
using osu.Game.Rulesets.EmptyExample.Objects.Drawables;
using osu.Game.Rulesets.EmptyExample.Replays;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.EmptyExample.UI
{
    [Cached]
    public partial class DrawableEmptyExampleRuleset : DrawableRuleset<EmptyExampleHitObject>
    {
        public DrawableEmptyExampleRuleset(EmptyExampleRuleset ruleset, IBeatmap beatmap, IReadOnlyList<Mod> mods = null)
            : base(ruleset, beatmap, mods)
        {
        }

        public override PlayfieldAdjustmentContainer CreatePlayfieldAdjustmentContainer() => new EmptyExamplePlayfieldAdjustmentContainer();

        protected override Playfield CreatePlayfield() => new EmptyExamplePlayfield();

        protected override ReplayInputHandler CreateReplayInputHandler(Replay replay) => new EmptyExampleFramedReplayInputHandler(replay);

        public override DrawableHitObject<EmptyExampleHitObject> CreateDrawableRepresentation(EmptyExampleHitObject h) => new DrawableEmptyExampleHitObject(h);

        protected override PassThroughInputManager CreateInputManager() => new EmptyExampleInputManager(Ruleset?.RulesetInfo);
    }
}
