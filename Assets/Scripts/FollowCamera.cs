using UnityEngine;

/// <summary>
/// Smoothly follows a target (e.g. the rolling ball) from above and behind.
/// Keeps a fixed height and distance for a clear view of the play area.
/// </summary>
public class FollowCamera : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("Transform to follow (assign the Player sphere).")]
    [SerializeField] private Transform target;

    [Header("Position")]
    [Tooltip("Height of the camera above the ground (Y).")]
    [SerializeField] private float height = 12f;

    [Tooltip("Distance behind the target along the forward direction (XZ offset).")]
    [SerializeField] private float distance = 8f;

    [Header("Smoothing")]
    [Tooltip("How quickly the camera catches up (lower = smoother, higher = snappier).")]
    [SerializeField] [Range(1f, 30f)] private float smoothSpeed = 8f;

    [Tooltip("If true, camera rotation follows ball movement direction; otherwise fixed angle.")]
    [SerializeField] private bool rotateWithMovement = true;

    [Tooltip("Rotation smoothing when following movement direction.")]
    [SerializeField] [Range(1f, 20f)] private float rotationSmoothSpeed = 6f;

    private Vector3 _currentVelocity;

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 targetPos = target.position;
        Vector3 flatTarget = new Vector3(targetPos.x, 0f, targetPos.z);

        // Desired camera position: behind and above the target
        Vector3 offset = Vector3.back * distance + Vector3.up * height;
        Quaternion lookRotation = Quaternion.identity;

        if (rotateWithMovement)
        {
            Rigidbody rb = target.GetComponent<Rigidbody>();
            if (rb != null && rb.linearVelocity.sqrMagnitude > 0.5f)
            {
                Vector3 moveDir = rb.linearVelocity;
                moveDir.y = 0f;
                if (moveDir.sqrMagnitude > 0.01f)
                    lookRotation = Quaternion.LookRotation(moveDir.normalized);
            }
        }
        else
        {
            lookRotation = Quaternion.Euler(45f, 0f, 0f); // Top-down-ish angle
        }

        Vector3 desiredPosition = flatTarget + lookRotation * offset;
        desiredPosition.y = height; // Keep camera at fixed height

        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref _currentVelocity, 1f / smoothSpeed);

        // Look at the target (slightly above ground for better view)
        Vector3 lookAt = targetPos + Vector3.up * 1f;
        transform.LookAt(lookAt);
    }

    /// <summary>
    /// Assign target at runtime (e.g. from bootstrap).
    /// </summary>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
