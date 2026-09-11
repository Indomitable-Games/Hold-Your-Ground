using UnityEditor;

namespace HoldYourGround.Editor.ContentGenerators;

public static class GenerateAllContent
{
    [MenuItem("Hold Your Ground/Content/Generate All Sample Content")]
    public static void Generate()
    {
        ResourceContentGenerator.Generate();
        PlanetContentGenerator.Generate();
        FactionContentGenerator.Generate();
        ItemContentGenerator.Generate();
        EnemyContentGenerator.Generate();
        BattleContentGenerator.Generate();
        SettingsContentGenerator.Generate();
    }
}
