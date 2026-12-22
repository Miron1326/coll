using System;

public static class PlayerEvents
{
    public static event Action OnJump;
    public static event Action OnJumpError;
    public static event Action OnPlayerDeath;
    public static event Action OnMouseClick;
    public static event Action OnWorldRestart;


    //________________________________________________________________
    public static void Jump() => OnJump?.Invoke();
    public static void JumpError() => OnJumpError?.Invoke();
    public static void DeadthPlayer() => OnPlayerDeath?.Invoke();
    public static void MouseClick() => OnMouseClick?.Invoke();
    public static void RestartWorld() => OnWorldRestart?.Invoke();
}
