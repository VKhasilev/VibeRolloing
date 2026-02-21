using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Controls the rolling ball using device tilt (accelerometer/gyroscope) on mobile
/// and WASD keyboard in the editor. Uses Rigidbody forces for physics-based movement.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Force applied to the ball based on tilt/input (higher = more responsive).")]
    [SerializeField] private float moveForce = 18f;

    [Tooltip("Maximum velocity magnitude (clamped) to prevent runaway speed.")]
    [SerializeField] private float maxSpeed = 15f;

    [Header("Tilt (Mobile)")]
    [Tooltip("Sensitivity of accelerometer input. Adjust for device orientation.")]
    [SerializeField] private float tiltSensitivity = 1.5f;

    [Tooltip("Smoothing for accelerometer to reduce jitter.")]
    [SerializeField] [Range(0.01f, 1f)] private float tiltSmoothing = 0.15f;

    [Header("Editor (WASD)")]
    [Tooltip("Keyboard input strength when not on mobile.")]
    [SerializeField] private float keyboardSensitivity = 1f;

    private Rigidbody _rb;
    private Vector3 _smoothedAcceleration;
    private bool _useTilt;
    private static bool _loggedNoKeyboard;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _smoothedAcceleration = Vector3.zero;

#if UNITY_EDITOR || UNITY_STANDALONE
        _useTilt = false;
#else
        _useTilt = true;
#endif
    }

    private void FixedUpdate()
    {
        Vector3 inputDirection = GetInputDirection();
        if (inputDirection.sqrMagnitude < 0.01f)
            return;

        float strength = moveForce * (_useTilt ? tiltSensitivity : keyboardSensitivity);
        Vector3 force = new Vector3(inputDirection.x, 0f, inputDirection.z) * strength;
        _rb.AddForce(force);

        // Clamp horizontal speed (use .velocity for broad Unity version compatibility)
        Vector3 vel = _rb.linearVelocity;
        float y = vel.y;
        vel.y = 0f;
        if (vel.sqrMagnitude > maxSpeed * maxSpeed)
        {
            vel = vel.normalized * maxSpeed;
            vel.y = y;
            _rb.linearVelocity = vel;
        }
    }

    /// <summary>
    /// Returns movement direction: from accelerometer on mobile, from WASD in editor.
    /// </summary>
    private Vector3 GetInputDirection()
    {
        if (_useTilt)
        {
            Vector3 acc = Input.acceleration;
            _smoothedAcceleration = Vector3.Lerp(_smoothedAcceleration, acc, 1f - tiltSmoothing);
            return new Vector3(_smoothedAcceleration.x, 0f, _smoothedAcceleration.z);
        }

        return GetKeyboardDirection();
    }

    private Vector3 GetKeyboardDirection()
    {
        float h = 0f, v = 0f;

#if ENABLE_INPUT_SYSTEM
        Keyboard k = Keyboard.current;
        if (k != null)
        {
            if (k.wKey.isPressed || k.upArrowKey.isPressed) v += 1f;
            if (k.sKey.isPressed || k.downArrowKey.isPressed) v -= 1f;
            if (k.aKey.isPressed || k.leftArrowKey.isPressed) h -= 1f;
            if (k.dKey.isPressed || k.rightArrowKey.isPressed) h += 1f;
        }
        else if (!_loggedNoKeyboard && (_useTilt == false))
        {
            _loggedNoKeyboard = true;
            Debug.LogWarning("PlayerController: No keyboard focus. Click the Game window to use WASD.");
        }
#endif
#if !ENABLE_INPUT_SYSTEM
        // Legacy fallback only when old Input Manager is active (not when Input System package is the only handler)
        if (Mathf.Approximately(h, 0f) && Mathf.Approximately(v, 0f))
        {
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v += 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v -= 1f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) h -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) h += 1f;
        }
#endif

        Vector3 dir = new Vector3(h, 0f, v);
        return dir.sqrMagnitude > 0.01f ? dir.normalized : Vector3.zero;
    }
}
