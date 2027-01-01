using UnityEditor;


/*
 * this class and EnemyDebugConfig are needed to have the option to turn enemy debug on or off in the editor
 */
public static class EnemyDebugToggleEditor
{
    [MenuItem("Debug/Toggle Enemy Debug Colors")]
    public static void Toggle()
    {
        EnemyDebugConfig.ShowDebugColors = !EnemyDebugConfig.ShowDebugColors;
        // show checkmark in menu
        Menu.SetChecked("Debug/Toggle Enemy Debug Colors", EnemyDebugConfig.ShowDebugColors);
        UnityEngine.Debug.Log("Enemy debug colors: " + EnemyDebugConfig.ShowDebugColors);
    }
}