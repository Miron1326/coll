using UnityEngine;

public class WindowController : MonoBehaviour, ICloseable
{
    [Header("Настройки")]
    public bool isFinishWindow = false;
    public Transform closeButtonTransform;
    private Vector2 startTransformPosition;
    public bool IsClosed { get; private set; } = false;


    private void Start()
    {
        startTransformPosition = transform.position;
        PlayerEvents.OnWorldRestart += Restart;
    }
    public Vector2 GetButtonPosition()
    {
        return closeButtonTransform.position;
    }

    public void Close()
    {
        if (IsClosed) return;
        IsClosed = true;
        gameObject.SetActive(false);
    }

    public void Restart()
    {
        IsClosed = false;
        transform.position = startTransformPosition;
        gameObject.SetActive(true);
    }

    public GameObject GetGameObject()
    {
        return gameObject;
    }
}
