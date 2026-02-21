using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles level progression and persistence. Saves last played level in PlayerPrefs.
/// Configure level scene names in the Inspector (must match scenes in Build Settings).
/// </summary>
public class LevelManager : MonoBehaviour
{
    private const string LastLevelKey = "VibeRolling_LastLevel";

    public static LevelManager Instance { get; private set; }

    [Header("Levels")]
    [Tooltip("Scene names for each level, in order. Must be added to Build Settings.")]
    [SerializeField] private string[] levelSceneNames = { "SampleScene" };

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    /// <summary>0-based index of the last played level (saved).</summary>
    public static int GetLastLevelIndex()
    {
        return PlayerPrefs.GetInt(LastLevelKey, 0);
    }

    /// <summary>Save the current level index so Start can resume from here.</summary>
    public static void SaveLastLevel(int levelIndex)
    {
        levelIndex = Mathf.Clamp(levelIndex, 0, int.MaxValue);
        PlayerPrefs.SetInt(LastLevelKey, levelIndex);
        PlayerPrefs.Save();
    }

    /// <summary>Load the level the user last played (or first level if none saved).</summary>
    public void LoadLastLevel()
    {
        int index = GetLastLevelIndex();
        LoadLevel(index);
    }

    /// <summary>Load level by 0-based index. Saves as last level.</summary>
    public void LoadLevel(int levelIndex)
    {
        if (levelSceneNames == null || levelSceneNames.Length == 0)
        {
            Debug.LogError("LevelManager: No level scene names configured.");
            return;
        }
        int clamped = Mathf.Clamp(levelIndex, 0, levelSceneNames.Length - 1);
        SaveLastLevel(clamped);
        string sceneName = levelSceneNames[clamped];
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>Number of levels (for level select UI).</summary>
    public int LevelCount => levelSceneNames != null ? levelSceneNames.Length : 0;

    /// <summary>Scene name for level index (for display or loading).</summary>
    public string GetLevelSceneName(int index)
    {
        if (levelSceneNames == null || index < 0 || index >= levelSceneNames.Length)
            return "";
        return levelSceneNames[index];
    }
}
