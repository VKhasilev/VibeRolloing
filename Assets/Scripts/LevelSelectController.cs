using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Level selection screen: one button per level, Back to main menu.
/// Creates level buttons at runtime from LevelManager, or uses pre-assigned buttons.
/// </summary>
public class LevelSelectController : MonoBehaviour
{
    private const string MainMenuSceneName = "MainMenu";

    [Header("UI")]
    [SerializeField] private Transform levelButtonsContainer;
    [SerializeField] private GameObject levelButtonPrefab;
    [SerializeField] private Button backButton;

    [Header("Fallback (if no prefab)")]
    [Tooltip("If no prefab, buttons are created as simple Button with Text child.")]
    [SerializeField] private bool createButtonsIfNoPrefab = true;

    private void Awake()
    {
        if (backButton == null)
            backButton = FindButton("BackButton");
        if (backButton != null)
            backButton.onClick.AddListener(OnBackClicked);

        if (levelButtonsContainer == null)
            levelButtonsContainer = transform;

        BuildLevelButtons();
    }

    private void BuildLevelButtons()
    {
        var manager = LevelManager.Instance;
        if (manager == null || manager.LevelCount == 0)
            return;

        for (int i = 0; i < manager.LevelCount; i++)
        {
            int index = i;
            Button btn = CreateLevelButton(i);
            if (btn != null)
                btn.onClick.AddListener(() => OnLevelClicked(index));
        }
    }

    private Button CreateLevelButton(int levelIndex)
    {
        if (levelButtonPrefab != null)
        {
            var go = Instantiate(levelButtonPrefab, levelButtonsContainer);
            go.name = "Level" + (levelIndex + 1) + "Button";
            var label = go.GetComponentInChildren<UnityEngine.UI.Text>();
            if (label != null)
                label.text = "Level " + (levelIndex + 1);
            return go.GetComponent<Button>();
        }

        if (!createButtonsIfNoPrefab || levelButtonsContainer == null)
            return null;

        var buttonObj = new GameObject("Level" + (levelIndex + 1) + "Button");
        buttonObj.transform.SetParent(levelButtonsContainer, false);

        var rect = buttonObj.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(320f, 56f);

        var image = buttonObj.AddComponent<Image>();
        image.color = new Color(0.2f, 0.5f, 0.9f);

        var button = buttonObj.AddComponent<Button>();

        var textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);
        var textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        var text = textObj.AddComponent<Text>();
        text.text = "Level " + (levelIndex + 1);
        text.fontSize = 24;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;

        return button;
    }

    private void OnLevelClicked(int levelIndex)
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.LoadLevel(levelIndex);
    }

    private void OnBackClicked()
    {
        SceneManager.LoadScene(MainMenuSceneName);
    }

    private static Button FindButton(string withName)
    {
        foreach (var b in FindObjectsByType<Button>(FindObjectsSortMode.None))
            if (b.gameObject.name == withName)
                return b;
        return null;
    }
}
