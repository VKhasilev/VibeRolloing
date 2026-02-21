using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

/// <summary>
/// Creates the Main Menu scene (clean, centered UI). Two-scene setup: MainMenu + game scene (e.g. SampleScene).
/// Run: Tools → VibeRolling → Setup Main Menu Scenes. Add MainMenu and your game scene to Build Settings (MainMenu first).
/// </summary>
public static class MenuSceneSetup
{
    private const string MenuPath = "Tools/VibeRolling/Setup Main Menu Scenes";
    private const string ScenesFolder = "Assets/Scenes";
    private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string GameScenePath = "Assets/Scenes/SampleScene.unity";

    [MenuItem(MenuPath)]
    public static void SetupMenuScenes()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Exit Play mode before running Setup Main Menu Scenes (click the Play button to stop).");
            return;
        }
        EnsureScenesFolder();
        CreateMainMenuScene();
        AddScenesToBuildSettingsIfNeeded();
        Debug.Log("Main Menu scene created. Build Order: MainMenu (0), then your game scene (e.g. SampleScene).");
    }

    private static void EnsureScenesFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
        {
            if (!AssetDatabase.IsValidFolder("Assets"))
                AssetDatabase.CreateFolder("Assets", "Scenes");
            else
                AssetDatabase.CreateFolder("Assets", "Scenes");
        }
    }

    private static void CreateMainMenuScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var cam = Object.FindFirstObjectByType<Camera>();
        if (cam != null)
        {
            cam.gameObject.name = "Menu Camera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.12f, 0.12f, 0.18f);
        }
        Object.DestroyImmediate(Object.FindFirstObjectByType<Light>()?.gameObject);

        // LevelManager (persists across scenes)
        var levelManagerGo = new GameObject("LevelManager");
        levelManagerGo.AddComponent<LevelManager>();

        // EventSystem (required for UI) – use Input System module when new Input System is active
        var eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
#if ENABLE_INPUT_SYSTEM
        eventSystem.AddComponent<InputSystemUIInputModule>();
#else
        eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
#endif

        // Canvas
        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<GraphicRaycaster>();
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        scaler.referencePixelsPerUnit = 100f;

        // Title
        var title = CreateText(canvasGo.transform, "Title", "VibeRolling", 48);
        var titleRect = title.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.85f);
        titleRect.anchorMax = new Vector2(0.5f, 0.85f);
        titleRect.pivot = new Vector2(0.5f, 0.5f);
        titleRect.anchoredPosition = Vector2.zero;
        titleRect.sizeDelta = new Vector2(600, 80);

        // Start button
        var startBtn = CreateButton(canvasGo.transform, "StartButton", "Start", new Vector2(0.5f, 0.5f), new Vector2(320, 64));
        startBtn.GetComponent<Image>().color = new Color(0.15f, 0.5f, 0.2f);

        // Choose Level button (below Start)
        var chooseBtn = CreateButton(canvasGo.transform, "ChooseLevelButton", "Choose Level", new Vector2(0.5f, 0.38f), new Vector2(320, 64));
        chooseBtn.GetComponent<Image>().color = new Color(0.2f, 0.4f, 0.7f);

        var menuControllerGo = new GameObject("MainMenuController");
        menuControllerGo.transform.SetParent(canvasGo.transform, false);
        menuControllerGo.AddComponent<MainMenuController>();

        EditorSceneManager.SaveScene(scene, MainMenuScenePath);
    }

    private static GameObject CreateButton(Transform parent, string name, string label, Vector2 anchorY, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, anchorY.y);
        rect.anchorMax = new Vector2(0.5f, anchorY.y);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
        var image = go.AddComponent<Image>();
        image.color = new Color(0.25f, 0.45f, 0.75f);
        go.AddComponent<Button>();

        var textGo = new GameObject("Text");
        textGo.transform.SetParent(go.transform, false);
        var textRect = textGo.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        var text = textGo.AddComponent<Text>();
        text.text = label;
        text.fontSize = 28;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        return go;
    }

    private static GameObject CreateText(Transform parent, string name, string content, int fontSize)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        var text = go.AddComponent<Text>();
        text.text = content;
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        return go;
    }

    private static void AddScenesToBuildSettingsIfNeeded()
    {
        var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (!list.Exists(s => s.path == MainMenuScenePath))
            list.Insert(0, new EditorBuildSettingsScene(MainMenuScenePath, true));
        if (!list.Exists(s => s.path == GameScenePath))
            list.Add(new EditorBuildSettingsScene(GameScenePath, true));
        EditorBuildSettings.scenes = list.ToArray();
    }
}
