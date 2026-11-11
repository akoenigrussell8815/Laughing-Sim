using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Keeps track of levels, saved stars and scene loading. This is not attached to anything.
// To rename a scene or add a level, change the names below. Every scene must also be in
// File > Build Profiles > Scene List.
public static class GameProgress
{
    public const string MenuScene = "MainMenu";
    // Scene names exactly as the files are named in Assets/Scenes (matching ignores upper/lower case)
    public static readonly string[] LevelScenes = { "level1", "level2", "level3" };
    // Names shown at the start of each level
    public static readonly string[] LevelNames = { "Homeroom", "Test Day", "Hostage Situation" };
    public const int MaxStars = 3;

    // Set to true while testing to unlock every level
    public static bool UnlockEverything = false;

    static string Key(int levelIndex)
    {
        return "Stars_Level" + (levelIndex + 1);
    }

    public static string LevelName(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= LevelNames.Length) return "";
        return LevelNames[levelIndex];
    }

    // Stars earned on a level (0 = not completed yet)
    public static int GetStars(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= LevelScenes.Length) return 0;
        return PlayerPrefs.GetInt(Key(levelIndex), 0);
    }

    // Saves the stars only if they beat the old best
    public static void SaveStars(int levelIndex, int stars)
    {
        if (levelIndex < 0 || levelIndex >= LevelScenes.Length) return;

        if (stars > GetStars(levelIndex))
        {
            PlayerPrefs.SetInt(Key(levelIndex), Mathf.Clamp(stars, 0, MaxStars));
            PlayerPrefs.Save();
        }
    }

    // Level 1 is always open; each other level opens once the one before it is finished
    public static bool IsUnlocked(int levelIndex)
    {
        if (UnlockEverything || levelIndex <= 0) return true;
        return GetStars(levelIndex - 1) > 0;
    }

    // Which level the current scene is (0, 1, 2), or -1 if it isn't a level scene
    public static int CurrentLevelIndex()
    {
        string current = SceneManager.GetActiveScene().name;

        for (int i = 0; i < LevelScenes.Length; i++)
        {
            if (string.Equals(LevelScenes[i], current, StringComparison.OrdinalIgnoreCase))
                return i;
        }

        return -1;
    }

    public static bool HasNextLevel(int levelIndex)
    {
        return levelIndex >= 0 && levelIndex + 1 < LevelScenes.Length;
    }

    // The first level that hasn't been finished yet (level 1 again once everything is done)
    public static int NextUnfinishedLevel()
    {
        for (int i = 0; i < LevelScenes.Length; i++)
        {
            if (GetStars(i) == 0) return i;
        }

        return 0;
    }

    // Scenes always start unpaused and with sound on
    static void Unpause()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    public static void LoadLevel(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= LevelScenes.Length) return;

        Unpause();
        SceneManager.LoadScene(LevelScenes[levelIndex]);
    }

    public static void ReloadCurrent()
    {
        Unpause();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public static void LoadMenu()
    {
        Unpause();
        SceneManager.LoadScene(MenuScene);
    }

    public static void ResetAll()
    {
        for (int i = 0; i < LevelScenes.Length; i++) PlayerPrefs.DeleteKey(Key(i));
        PlayerPrefs.Save();
    }
}
