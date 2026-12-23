using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private float interactRadius = 1.8f;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    private IInfectable currentTarget;
    public IInfectable CurrentTarget => currentTarget;

    void Update()
    {
        FindNearest();

        if (currentTarget == null) return;

        if (currentTarget.RequiresHold)
        {
            if (Input.GetKey(interactKey))
                currentTarget.TickInfection(Time.deltaTime);
            else
                currentTarget.DecayInfection(Time.deltaTime);
        }
        else
        {
            if (Input.GetKeyDown(interactKey) && !currentTarget.IsInfected)
            {
                currentTarget.InfectInstant();
                PlayerEvents.WindowInfected();
            }
        }
    }

    private void FindNearest()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRadius);
        float minDist = Mathf.Infinity;
        IInfectable nearest = null;

        foreach (var hit in hits)
        {
            var infectable = hit.GetComponent<IInfectable>();
            if (infectable == null || infectable.IsInfected) continue;

            float dist = Vector2.Distance(transform.position, hit.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = infectable;
            }
        }
        currentTarget = nearest;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}