// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Types;
using osu.Game.Rulesets.Kotoba.Objects;
using osuTK;

namespace osu.Game.Rulesets.Kotoba.Beatmaps
{
    public class KotobaBeatmapConverter : BeatmapConverter<KotobaReadingHitObject>
    {

        private const double MINIMUM_SPACING_TIME = 2000; // 2 seconds in milliseconds
        private double lastHitTime = double.MinValue;

        public KotobaBeatmapConverter(IBeatmap beatmap, Ruleset ruleset)
            : base(beatmap, ruleset)
        {
        }

        public override bool CanConvert() => Beatmap.HitObjects.All(h => h is IHasPosition);

        // protected override IEnumerable<KotobaReadingHitObject> ConvertHitObject(HitObject original, IBeatmap beatmap, CancellationToken cancellationToken)
        // {
        //     yield return new KotobaReadingHitObject
        //     {
        //         Samples = original.Samples,
        //         StartTime = original.StartTime,
        //         Position = (original as IHasPosition)?.Position ?? Vector2.Zero,
        //     };
        // }

        protected override IEnumerable<KotobaReadingHitObject> ConvertHitObject(HitObject original, IBeatmap beatmap, CancellationToken cancellationToken)
        {
            // Skip if this hit would be too close to the last one
            if (original.StartTime < lastHitTime + MINIMUM_SPACING_TIME)
                yield break;

            // Update the last hit time
            lastHitTime = original.StartTime;

            yield return new KotobaReadingHitObject
            {
                Samples = original.Samples,
                StartTime = original.StartTime,
                Position = (original as IHasPosition)?.Position ?? Vector2.Zero,
                // CenterCharacter = "あ", // Example character, replace with actual conversion logic
                // LeftChoice = "a",
                // RightChoice = "ka",
                // CorrectDirection = KotobaAction.SwipeLeft
            };
        }
    }
}
