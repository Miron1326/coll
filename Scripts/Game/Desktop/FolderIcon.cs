using UnityEngine;
using UnityEngine.SceneManagement;

public class FolderIcon : MonoBehaviour
{
    [Header("Настройки уровня")]
    [SerializeField] private string levelSceneName;
    [SerializeField] private Ability requiredAbility;

    [Header("Визуал")]
    [SerializeField] private Sprite lockedSprite;
    [SerializeField] private Sprite openSprite;

    private SpriteRenderer sr;
    private bool isUnlocked;
    private BoxCollider2D col;

    void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();
        CheckUnlock();
    }

    void CheckUnlock()
    {
        isUnlocked = requiredAbility == null
            || AbilityManager.Instance.HasAbility(requiredAbility);

        if (sr != null && lockedSprite != null && openSprite != null)
            sr.sprite = isUnlocked ? openSprite : lockedSprite;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            if (col.OverlapPoint(mousePos))
            {
                OnFolderClicked();
            }
        }
    }

    private void OnFolderClicked()
    {
        if (isUnlocked)
        {
            Debug.Log($"Заходим в уровень: {levelSceneName}");
            SceneManager.LoadScene(levelSceneName);
        }
        else
        {
            Debug.Log($"Папка закрыта. Нужна способность: {requiredAbility.abilityName}");
        }
    }
}