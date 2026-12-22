using UnityEngine;

public class PlayerFunctions : MonoBehaviour, IDamageble
{
    private Vector2 _startPositionPlayer;
    [SerializeField] private Animation animationWinWindow;

    private void Start()
    {
        _startPositionPlayer = transform.position;
    }

    public void TakeDamage()
    {
        transform.position = _startPositionPlayer;
        transform.rotation = Quaternion.identity;
        PlayerEvents.DeadthPlayer();
        PlayerEvents.RestartWorld();
    }

    public void PlayerWin()
    {
        animationWinWindow.Play();
    }
}
