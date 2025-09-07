// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.ComponentModel;
using osu.Framework.Input.Bindings;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.Kotoba
{
    public partial class KotobaInputManager : RulesetInputManager<KotobaAction>
    {
        public KotobaInputManager(RulesetInfo ruleset)
            : base(ruleset, 0, SimultaneousBindingMode.Unique)
        {
        }


    }

    // TODO: Split out the choices from the inputs if there is enough of a distinction?
    public enum KotobaAction
    {
        [Description("SwipeRight")]
        SwipeRight,

        [Description("SwipeLeft")]
        SwipeLeft,

        [Description("Invalid")]
        Invalid,
    }
}
