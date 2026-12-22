using UnityEngine;
public interface ICloseable
{
    bool IsClosed { get; }
    void Close();
    Vector2 GetButtonPosition();
    GameObject GetGameObject();
}