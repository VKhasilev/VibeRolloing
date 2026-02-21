using UnityEngine;

/// <summary>
/// Applies mobile-friendly settings at startup: target frame rate and (optionally) orientation.
/// Attach to a GameObject in the first scene (e.g. a persistent bootstrap or GameManager).
/// </summary>
public class MobileSettings : MonoBehaviour
{
    [Header("Frame Rate")]
    [SerializeField] private int targetFrameRate = 60;

    [Header("Orientation (handled in Player Settings for build)")]
    [Tooltip("If true, locks screen to landscape at runtime (optional; prefer Project Settings for release).")]
    [SerializeField] private bool lockLandscapeAtRuntime = false;

    private void Awake()
    {
        Application.targetFrameRate = targetFrameRate;
        QualitySettings.vSyncCount = 0; // Rely on targetFrameRate; set to 1 if you prefer VSync

#if UNITY_ANDROID || UNITY_IOS
        if (lockLandscapeAtRuntime)
        {
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
        }
#endif
    }
}
