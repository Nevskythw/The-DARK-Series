using UnityEngine;

public class Enemy_Damage : MonoBehaviour
{
    public Animator anim;
    public Health health;

    public float lifetime;

    private void OnEnable()
    {
        health.OnDamaged += HandleDamage;
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDamaged -= HandleDamage;
    }

    void HandleDamage()
    {
        anim.SetTrigger("isDamaged");
    }

    void HandleDeath()
    {
        Destroy(gameObject, lifetime);
    }
}
