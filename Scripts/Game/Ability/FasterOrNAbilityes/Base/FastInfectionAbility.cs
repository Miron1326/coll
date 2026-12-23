using UnityEngine;

[CreateAssetMenu(fileName = "FastInfection", menuName = "Game/Abilities/FastInfection")]
public class FastInfectionAbility : Ability
{
    [Header("Параметры быстрого заражения")]
    public float infectionSpeedMultiplier = 2f;

    public override void ApplyAbility(PlayerFunctions player)
    {
        // Здесь можно применить способность к игроку
        // Например, изменить параметр в PlayerInteract
        Debug.Log($"Получена способность: {abilityName} (скорость x{infectionSpeedMultiplier})");
    }
}