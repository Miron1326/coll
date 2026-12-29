using UnityEngine;

public class MouseCursor : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float cursorOffset = 0.1f; 

    private SpriteRenderer sr;
    private Vector2 targetPosition;
    private float smoothSpeed = 15f;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        sr = GetComponent<SpriteRenderer>();

        Cursor.visible = false;
    }

    void Update()
    {
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0;

        targetPosition = mouseWorldPos;
        transform.position = Vector2.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }

    void OnDestroy()
    {
        Cursor.visible = true;
    }
}