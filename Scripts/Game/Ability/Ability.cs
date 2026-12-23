using UnityEngine;

public class Ability : ScriptableObject
{
    [Header("Настройки способности")]
    public string abilityName;
    public string description;
    public Sprite icon;

    public virtual void ApplyAbility(PlayerFunctions player)
    {

    }
}