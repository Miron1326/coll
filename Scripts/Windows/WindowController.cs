using System.Xml;
using UnityEngine;

public class WindowController : MonoBehaviour, ICloseable, IRessetable, IInfectable
{
    [Header("Настройки")]
    public bool isFinishWindow = false;
    public Transform closeButtonTransform;
    private Vector2 startTransformPosition;
    public bool IsClosed { get; private set; } = false;

    [SerializeField] private string uniqueId;
    public string UniqueId => uniqueId;
    public bool IsDestroyed => IsClosed;
    public bool IsInfected { get; private set; } = false;
    public bool RequiresHold => false;
    public float Progress => IsInfected ? 1f : 0f;
    public float InfectionTime => 0f;
    public Transform GetTransform() => transform;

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
    public void InfectInstant()
    {
        if (IsInfected || IsClosed) return;
        IsInfected = true;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = Color.green;
        PlayerEvents.WindowInfected();
    }

    public void TickInfection(float dt) { }
    public void DecayInfection(float dt) { }

    public void Restart()
    {
        IsClosed = false;
        transform.position = startTransformPosition;
        gameObject.SetActive(true);
        IsInfected = false;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = Color.white;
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
