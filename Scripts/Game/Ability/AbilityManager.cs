using UnityEngine;
using System.Collections.Generic;

public class AbilityManager : MonoBehaviour
{
    public static AbilityManager Instance;
    private List<Ability> unlockedAbilities = new List<Ability>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable() => PlayerEvents.OnDataNodeInfected += UnlockAbility;
    void OnDisable() => PlayerEvents.OnDataNodeInfected -= UnlockAbility;

    private void UnlockAbility(Ability ability)
    {
        if (ability == null) return;

        if (!unlockedAbilities.Contains(ability))
        {
            unlockedAbilities.Add(ability);
            Debug.Log($"Получена способность: {ability.abilityName}");
            ability.ApplyAbility(null); 
        }
    }

    public bool HasAbility(Ability ability)
    {
        return unlockedAbilities.Contains(ability);
    }

    // Метод проверки по типу
    public bool HasAbility<T>() where T : Ability
    {
        return unlockedAbilities.Exists(a => a is T);
    }
}