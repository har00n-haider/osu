// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Game.Beatmaps;
using osu.Game.Rulesets.Kotoba.Objects;
using osu.Game.Rulesets.Replays;

namespace osu.Game.Rulesets.Kotoba.Replays
{
    public class KotobaAutoGenerator : AutoGenerator<KotobaReplayFrame>
    {
        public new Beatmap<KotobaReadingHitObject> Beatmap => (Beatmap<KotobaReadingHitObject>)base.Beatmap;

        public KotobaAutoGenerator(IBeatmap beatmap)
            : base(beatmap)
        {
        }

        protected override void GenerateFrames()
        {
            Frames.Add(new KotobaReplayFrame());

            foreach (KotobaReadingHitObject hitObject in Beatmap.HitObjects)
            {
                Frames.Add(new KotobaReplayFrame
                {
                    Time = hitObject.StartTime,
                    Position = hitObject.Position,
                });
            }
        }
    }
}
