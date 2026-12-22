using System.Xml;
using UnityEngine;

public class WindowController : MonoBehaviour, ICloseable, IRessetable
{
    [Header("Настройки")]
    public bool isFinishWindow = false;
    public Transform closeButtonTransform;
    private Vector2 startTransformPosition;
    public bool IsClosed { get; private set; } = false;

    [SerializeField] private string uniqueId;
    public string UniqueId => uniqueId;
    public bool IsDestroyed => IsClosed;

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

    public void ResetState()
    {
        IsClosed = false;
        gameObject.SetActive(true);
    }
}
