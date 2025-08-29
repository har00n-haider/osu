// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Types;
using osu.Game.Rulesets.HTestPippidonScrollingRuleset.Objects;
using osu.Game.Rulesets.HTestPippidonScrollingRuleset.UI;

namespace osu.Game.Rulesets.HTestPippidonScrollingRuleset.Beatmaps
{
    public class HTestPippidonScrollingRulesetBeatmapConverter : BeatmapConverter<HTestPippidonScrollingRulesetHitObject>
    {
        private readonly float minPosition;
        private readonly float maxPosition;

        public HTestPippidonScrollingRulesetBeatmapConverter(IBeatmap beatmap, Ruleset ruleset)
            : base(beatmap, ruleset)
        {
            if (beatmap.HitObjects.Any())
            {
                minPosition = beatmap.HitObjects.Min(getUsablePosition);
                maxPosition = beatmap.HitObjects.Max(getUsablePosition);
            }
        }

        public override bool CanConvert() => Beatmap.HitObjects.All(h => h is IHasXPosition && h is IHasYPosition);

        protected override IEnumerable<HTestPippidonScrollingRulesetHitObject> ConvertHitObject(HitObject original, IBeatmap beatmap, CancellationToken cancellationToken)
        {
            yield return new HTestPippidonScrollingRulesetHitObject
            {
                Samples = original.Samples,
                StartTime = original.StartTime,
                Lane = getLane(original)
            };
        }

        private int getLane(HitObject hitObject) => (int)Math.Clamp(
            (getUsablePosition(hitObject) - minPosition) / (maxPosition - minPosition) * HTestPippidonScrollingRulesetPlayfield.LANE_COUNT, 0, HTestPippidonScrollingRulesetPlayfield.LANE_COUNT - 1);

        private float getUsablePosition(HitObject h) => (h as IHasYPosition)?.Y ?? ((IHasXPosition)h).X;
    }
}
