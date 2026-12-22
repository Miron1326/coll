using UnityEngine;

public interface IRessetable
{
    string UniqueId { get; }      
    bool IsDestroyed { get; }    
    void ResetState();
}
