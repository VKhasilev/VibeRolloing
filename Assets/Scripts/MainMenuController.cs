using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Main menu: Start opens the default (first) scene. Choose Level does nothing for now.
/// Assign buttons in the Inspector or they are auto-found by name.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [Tooltip("Scene name to load when Start is clicked (e.g. SampleScene). Used if LevelManager is missing.")]
    [SerializeField] private string defaultSceneName = "SampleScene";

    [Header("Buttons (optional – will find by name if not set)")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button chooseLevelButton;

    private void Awake()
    {
        if (startButton == null)
            startButton = FindButton("StartButton");
        if (chooseLevelButton == null)
            chooseLevelButton = FindButton("ChooseLevelButton");

        if (startButton != null)
            startButton.onClick.AddListener(OnStartClicked);
        if (chooseLevelButton != null)
            chooseLevelButton.onClick.AddListener(OnChooseLevelClicked);
    }

    private void OnStartClicked()
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.LoadLevel(0); // default = first level
        else if (!string.IsNullOrEmpty(defaultSceneName))
            SceneManager.LoadScene(defaultSceneName);
        else
            SceneManager.LoadScene(1); // fallback: second scene in build order
    }

    private void OnChooseLevelClicked()
    {
        // Does nothing for now.
    }

    private static Button FindButton(string withName)
    {
        foreach (var b in FindObjectsByType<Button>(FindObjectsSortMode.None))
            if (b.gameObject.name == withName)
                return b;
        return null;
    }
}
