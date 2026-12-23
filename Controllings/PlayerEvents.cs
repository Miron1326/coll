using System;

public static class PlayerEvents
{
    public static event Action OnJump;
    public static event Action OnJumpError;
    public static event Action OnPlayerDeath;
    public static event Action OnMouseClick;
    public static event Action OnWorldRestart;
    public static event Action<Checkpoint> OnCheckpointActivated;
    public static event Action OnWindowInfected;
    public static event Action<Ability> OnDataNodeInfected;


    //________________________________________________________________
    public static void Jump() => OnJump?.Invoke();
    public static void JumpError() => OnJumpError?.Invoke();
    public static void DeadthPlayer() => OnPlayerDeath?.Invoke();
    public static void MouseClick() => OnMouseClick?.Invoke();
    public static void RestartWorld() => OnWorldRestart?.Invoke();
    public static void CheckPointEnter(Checkpoint checkpoint) => OnCheckpointActivated?.Invoke(checkpoint);
    public static void WindowInfected() => OnWindowInfected?.Invoke();
    public static void DataNodeInfected(Ability ability) => OnDataNodeInfected?.Invoke(ability);
}
