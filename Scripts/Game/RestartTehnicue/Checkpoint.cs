using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private string checkpointId = "checkpoint_1";
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color activeColor = Color.green;
    [SerializeField] private Color inactiveColor = Color.gray;

    private bool isActivated = false;
    private HashSet<string> destroyedBeforeCheckpoint = new HashSet<string>();

    void Start()
    {
        UpdateVisual();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isActivated)
        {
            isActivated = true;
            SaveWorldState();
            UpdateVisual();
            PlayerEvents.CheckPointEnter(this);
            Debug.Log($"Чекпоинт активирован: {checkpointId}");
        }
    }

    private void SaveWorldState()
    {
        // Запоминаем все уничтоженные объекты на момент активации чекпоинта
        destroyedBeforeCheckpoint.Clear();

        var resettables = FindObjectsOfType<MonoBehaviour>().OfType<IRessetable>();
        foreach (var resettable in resettables)
        {
            if (resettable.IsDestroyed)
            {
                destroyedBeforeCheckpoint.Add(resettable.UniqueId);
            }
        }
    }

    public string GetCheckpointId() => checkpointId;

    public HashSet<string> GetDestroyedBeforeCheckpoint() => destroyedBeforeCheckpoint;

    public Transform GetTransform() => transform;

    private void UpdateVisual()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = isActivated ? activeColor : inactiveColor;
    }
}
