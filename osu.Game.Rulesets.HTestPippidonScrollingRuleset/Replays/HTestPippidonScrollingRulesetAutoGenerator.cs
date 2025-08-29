// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.HTestPippidonScrollingRuleset.Objects;
using osu.Game.Rulesets.HTestPippidonScrollingRuleset.UI;
using osu.Game.Rulesets.Replays;

namespace osu.Game.Rulesets.HTestPippidonScrollingRuleset.Replays
{
    public class HTestPippidonScrollingRulesetAutoGenerator : AutoGenerator<HTestPippidonScrollingRulesetReplayFrame>
    {
        public new Beatmap<HTestPippidonScrollingRulesetHitObject> Beatmap => (Beatmap<HTestPippidonScrollingRulesetHitObject>)base.Beatmap;

        public HTestPippidonScrollingRulesetAutoGenerator(IBeatmap beatmap)
            : base(beatmap)
        {
        }

        protected override void GenerateFrames()
        {
            int currentLane = 0;

            Frames.Add(new HTestPippidonScrollingRulesetReplayFrame());

            foreach (HTestPippidonScrollingRulesetHitObject hitObject in Beatmap.HitObjects)
            {
                if (currentLane == hitObject.Lane)
                    continue;

                int totalTravel = Math.Abs(hitObject.Lane - currentLane);
                var direction = hitObject.Lane > currentLane ? HTestPippidonScrollingRulesetAction.MoveDown : HTestPippidonScrollingRulesetAction.MoveUp;

                double time = hitObject.StartTime - 5;

                if (totalTravel == HTestPippidonScrollingRulesetPlayfield.LANE_COUNT - 1)
                    addFrame(time, direction == HTestPippidonScrollingRulesetAction.MoveDown ? HTestPippidonScrollingRulesetAction.MoveUp : HTestPippidonScrollingRulesetAction.MoveDown);
                else
                {
                    time -= totalTravel * KEY_UP_DELAY;

                    for (int i = 0; i < totalTravel; i++)
                    {
                        addFrame(time, direction);
                        time += KEY_UP_DELAY;
                    }
                }

                currentLane = hitObject.Lane;
            }
        }

        private void addFrame(double time, HTestPippidonScrollingRulesetAction direction)
        {
            Frames.Add(new HTestPippidonScrollingRulesetReplayFrame(direction) { Time = time });
            Frames.Add(new HTestPippidonScrollingRulesetReplayFrame { Time = time + KEY_UP_DELAY }); //Release the keys as well
        }
    }
}
