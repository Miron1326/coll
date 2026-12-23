using UnityEngine;

public class DataNode : MonoBehaviour, IInfectable, IRessetable
{
    [Header("Настройки")]
    [SerializeField] private Ability ability;
    [SerializeField] private float infectionTime = 4f;
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private string uniqueId = "data_node_1";
    [SerializeField] private bool requiresHold = true;

    private Vector2 startPosition;
    private Color originalColor;

    // --- IInfectable ---
    public bool IsInfected { get; private set; }
    public bool RequiresHold => requiresHold;
    public float Progress { get; private set; }
    public float InfectionTime => infectionTime;
    // --- IRessetable ---
    public string UniqueId => uniqueId;
    public bool IsDestroyed => IsInfected;

    void Start()
    {
        startPosition = transform.position;
        if (sr != null) originalColor = sr.color;
        PlayerEvents.OnWorldRestart += ResetState;
    }

    void OnDestroy()
    {
        PlayerEvents.OnWorldRestart -= ResetState;
    }

    public void TickInfection(float dt)
    {
        if (IsInfected) return;
        float timeMultiplier = 1f;
        if (AbilityManager.Instance.HasAbility<FastInfectionAbility>())
        {
            timeMultiplier = 0.5f;
        }
        Progress = Mathf.Clamp01(Progress + dt / (infectionTime * timeMultiplier));
        if (sr != null) sr.color = Color.Lerp(originalColor, Color.green, Progress);
        if (Progress >= 1f) Complete();
    }

    public void InfectInstant() { }

    public void DecayInfection(float dt)
    {
        if (IsInfected) return;
        Progress = Mathf.Clamp01(Progress - dt * 0.5f);
        if (sr != null) sr.color = Color.Lerp(originalColor, Color.green, Progress);
    }

    public Transform GetTransform() => transform;

    private void Complete()
    {
        IsInfected = true;
        Progress = 1f;
        PlayerEvents.DataNodeInfected(ability);
    }

    // --- IRessetable ---
    public void ResetState()
    {
        IsInfected = false;
        Progress = 0f;
        transform.position = startPosition;
        if (sr != null) sr.color = originalColor;
    }
}