// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Game.Beatmaps;
using osu.Game.Rulesets.EmptyExample.Objects;
using osu.Game.Rulesets.Replays;

namespace osu.Game.Rulesets.EmptyExample.Replays
{
    public class EmptyExampleAutoGenerator : AutoGenerator<EmptyExampleReplayFrame>
    {
        public new Beatmap<EmptyExampleHitObject> Beatmap => (Beatmap<EmptyExampleHitObject>)base.Beatmap;

        public EmptyExampleAutoGenerator(IBeatmap beatmap)
            : base(beatmap)
        {
        }

        protected override void GenerateFrames()
        {
            Frames.Add(new EmptyExampleReplayFrame());

            foreach (EmptyExampleHitObject hitObject in Beatmap.HitObjects)
            {
                Frames.Add(new EmptyExampleReplayFrame
                {
                    Time = hitObject.StartTime,
                    Position = hitObject.Position,
                });
            }
        }
    }
}
