using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class CursorEnemy : MonoBehaviour
{
    [SerializeField] public List<GameObject> canCloseWindowsList = new List<GameObject>();
    private float speed = 5f;
    private float closeRadius = 0.01f;
    [SerializeField]private bool isActive = false;
    private Vector2 startPosition;
    private ICloseable currentTarget;


    private void Start()
    {
        startPosition = transform.position;
        PlayerEvents.OnWorldRestart += Restart;
    }
    void Update()
    {
        if (isActive)
        {
            FindNearestWindow(canCloseWindowsList);

            if (currentTarget != null)
            {
                Vector2 targetPos = currentTarget.GetButtonPosition();
                transform.position = Vector2.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

                if (Vector2.Distance(transform.position, targetPos) < closeRadius)
                {
                    currentTarget.Close();
                    PlayerEvents.MouseClick();
                    currentTarget = null;
                }
            }
        }
    }

    private void FindNearestWindow(List<GameObject> canClose)
    {
        var windows = FindObjectsOfType<MonoBehaviour>().OfType<ICloseable>();

        float minDistance = Mathf.Infinity;
        ICloseable nearest = null;

        foreach (ICloseable window in windows)
        {
            if (window.IsClosed) continue;
            if (canClose.Contains(window.GetGameObject()))
            {
                float dist = Vector2.Distance(transform.position, window.GetButtonPosition());
                if (dist < minDistance)
                {
                    minDistance = dist;
                    nearest = window;
                }
            }

            
        }
        if(nearest != null) currentTarget = nearest;
    }

    private void Restart()
    {
        transform.position = startPosition;
        isActive = false;
        currentTarget = null;
    }

    public void ActivateMouse()
    {
        isActive = true;
    }
    public void DeactivateMouse()
    {
        isActive = false;
    }
}