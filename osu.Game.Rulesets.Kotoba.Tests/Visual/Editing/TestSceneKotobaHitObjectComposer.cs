
using NUnit.Framework;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Kotoba.Tests.Editor
{
    [TestFixture]
    public partial class TestSceneKotobaEditor : EditorTestScene
    {
        protected override Ruleset CreateEditorRuleset() => new KotobaRuleset();
    }
}


