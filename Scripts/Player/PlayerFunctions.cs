using UnityEngine;

public class PlayerFunctions : MonoBehaviour, IDamageble
{
    private Vector2 _startPositionPlayer;
    public Checkpoint _lastCheckpoint;

    [SerializeField] private Animation animationWinWindow;

    private void Start()
    {
        _startPositionPlayer = transform.position;
    }

    public void SetCheckpoint(Checkpoint checkpoint)
    {
        _lastCheckpoint = checkpoint;
    }

    void OnEnable() => PlayerEvents.OnCheckpointActivated += SetCheckpoint;
    void OnDisable() => PlayerEvents.OnCheckpointActivated -= SetCheckpoint;

    public void TakeDamage()
    {
        // Определяем точку респавна: чекпоинт или стартовая
        Vector2 respawnPosition = _lastCheckpoint != null
            ? _lastCheckpoint.GetTransform().position
            : _startPositionPlayer;

        transform.position = respawnPosition;
        transform.rotation = Quaternion.identity;

        PlayerEvents.DeadthPlayer();
        PlayerEvents.RestartWorld();
    }

    public void PlayerWin()
    {
        animationWinWindow.Play();
    }

    public Transform GetTransform()
    {
        return transform;
    }
}