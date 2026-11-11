using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;

// Editor-only helper. Every time scripts reload, it makes sure the menu and all the level
// scenes are in the build's Scene List, so loading a level by name always works.
// It only ever adds scenes that are missing. It never removes or reorders yours.
[InitializeOnLoad]
public static class LaughingSimSetup
{
    static readonly string[] Scenes =
    {
        "Assets/Scenes/MainMenu.unity",
        "Assets/Scenes/level1.unity",
        "Assets/Scenes/level2.unity",
        "Assets/Scenes/level3.unity",
    };

    static LaughingSimSetup()
    {
        EditorApplication.delayCall += EnsureScenesInBuild;
    }

    static void EnsureScenesInBuild()
    {
        List<EditorBuildSettingsScene> list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool changed = false;

        foreach (string path in Scenes)
        {
            if (!File.Exists(path)) continue;   // not made yet

            bool found = false;
            foreach (EditorBuildSettingsScene scene in list)
            {
                if (!string.Equals(scene.path, path, StringComparison.OrdinalIgnoreCase)) continue;

                found = true;
                if (!scene.enabled)
                {
                    scene.enabled = true;
                    changed = true;
                }
            }

            if (!found)
            {
                list.Add(new EditorBuildSettingsScene(path, true));
                changed = true;
            }
        }

        if (changed) EditorBuildSettings.scenes = list.ToArray();
    }
}
