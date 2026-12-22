using UnityEngine;

public class DeadthZone : MonoBehaviour, IDamage
{
    public void Damage(IDamageble DamagebleScript)
    {
        DamagebleScript.TakeDamage();
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<IDamageble>(out var damageable))
        {
            Damage(damageable);
        }
    }

    public void Restart()
    {
        throw new System.NotImplementedException();
    }
}
