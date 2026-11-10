using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Keeps track of levels, saved stars and scene loading. This is not attached to anything.
// To rename a scene or add a level, change the names below. Every scene must also be in
// File > Build Profiles > Scene List.
public static class GameProgress
{
    public const string MenuScene = "MainMenu";
    public static readonly string[] LevelScenes = { "Level1", "Level2", "Level3" };
    public const int MaxStars = 3;

    // Set to true while testing to unlock every level
    public static bool UnlockEverything = false;

    static string Key(int levelIndex)
    {
        return "Stars_Level" + (levelIndex + 1);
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
        return Array.IndexOf(LevelScenes, SceneManager.GetActiveScene().name);
    }

    public static bool HasNextLevel(int levelIndex)
    {
        return levelIndex >= 0 && levelIndex + 1 < LevelScenes.Length;
    }

    public static void LoadLevel(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= LevelScenes.Length) return;

        Time.timeScale = 1f;
        SceneManager.LoadScene(LevelScenes[levelIndex]);
    }

    public static void ReloadCurrent()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public static void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(MenuScene);
    }

    public static void ResetAll()
    {
        for (int i = 0; i < LevelScenes.Length; i++) PlayerPrefs.DeleteKey(Key(i));
        PlayerPrefs.Save();
    }
}
