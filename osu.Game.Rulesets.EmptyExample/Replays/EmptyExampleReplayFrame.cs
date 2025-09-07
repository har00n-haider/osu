// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Game.Rulesets.Replays;
using osuTK;

namespace osu.Game.Rulesets.EmptyExample.Replays
{
    public class EmptyExampleReplayFrame : ReplayFrame
    {
        public Vector2 Position;

        public override bool IsEquivalentTo(ReplayFrame other)
            => other is EmptyExampleReplayFrame emptyexampleFrame && Time == emptyexampleFrame.Time && Position == emptyexampleFrame.Position;
    }
}
