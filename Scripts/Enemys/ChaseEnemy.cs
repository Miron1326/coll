using System.Linq;
using UnityEngine;

public class ChaseEnemy : MonoBehaviour, IDamage
{
    private float speedX = 8f;
    private float speedY = 1.5f;
    private float attackRadius = 0.3f;
    private IDamageble currentTarget;
    private Vector2 _startPosition;

    private void Start()
    {
        _startPosition = transform.position;
        PlayerEvents.OnWorldRestart += Restart;
    }

    void Update()
    {
        FindNearestTarget();

        if (currentTarget != null)
        {
            Damage(currentTarget);
        }
    }

    private void FindNearestTarget()
    {
        if (currentTarget != null)
        {
            Transform targetTransform = currentTarget.GetTransform();
            if (targetTransform == null || !targetTransform.gameObject.activeSelf)
            {
                currentTarget = null;
            }
        }

        if (currentTarget != null) return;

        var targets = FindObjectsOfType<MonoBehaviour>().OfType<IDamageble>();
        float minDistance = Mathf.Infinity;
        IDamageble nearest = null;

        foreach (var target in targets)
        {
            Transform targetTransform = target.GetTransform();
            if (targetTransform == null) continue;

            float dist = Vector2.Distance(transform.position, targetTransform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                nearest = target;
            }
        }
        currentTarget = nearest;
    }

    public void Damage(IDamageble DamagebleScript)
    {
        Vector2 targetPos = currentTarget.GetTransform().position;
        Vector2 direction = (targetPos - (Vector2)transform.position).normalized;

        Vector2 movement = new Vector2(direction.x * speedX, direction.y * speedY);
        transform.position += (Vector3)(movement * Time.deltaTime);

        if (Vector2.Distance(transform.position, targetPos) < attackRadius)
        {
            DamagebleScript.TakeDamage();
            currentTarget = null;
        }
    }

    public void Restart()
    {
        transform.position = _startPosition;
    }
}
