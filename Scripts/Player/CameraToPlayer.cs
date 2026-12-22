using UnityEngine;

public class CameraToPlayer : MonoBehaviour
{
    [SerializeField] private Transform target;
    private float smoothTimeX = 0.25f;
    private float smoothTimeY = 0.25f;
    private float fallSmoothTime = 0.05f;
    private float offsetY = 1.5f;
    private float groundOffset = 1f;

    private Vector2 minBounds = new Vector2(-20f, -5f);
    private Vector2 maxBounds = new Vector2(50f, 10f);
    private bool useBounds = false;

    private float velocityX;
    private float velocityY;

    void LateUpdate()
    {
        if (target == null) return;

        float targetX = target.position.x;
        float targetY = target.position.y + offsetY - groundOffset;

        if (useBounds)
        {
            targetX = Mathf.Clamp(targetX, minBounds.x, maxBounds.x);
            targetY = Mathf.Clamp(targetY, minBounds.y, maxBounds.y);
        }

        Rigidbody2D rb = target.GetComponent<Rigidbody2D>();
        bool isFalling = rb != null && rb.linearVelocity.y < -0.1f;
        float currentSmoothY = isFalling ? fallSmoothTime : smoothTimeY;

        float newX = Mathf.SmoothDamp(
            transform.position.x,
            targetX,
            ref velocityX,
            smoothTimeX
        );

        float newY = Mathf.SmoothDamp(
            transform.position.y,
            targetY,
            ref velocityY,
            currentSmoothY
        );

        transform.position = new Vector3(newX, newY, transform.position.z);
    }
}
