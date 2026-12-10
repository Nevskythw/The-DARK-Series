using UnityEngine;

public class Enemy_Damage : MonoBehaviour
{
    [SerializeField] private Enemy enemy;

    private bool isDead;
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

    void HandleDamage(Vector2 sourcePosition)
    {
        int knockbackDir = 0;
        knockbackDir = transform.position.x > sourcePosition.x ? 1 : -1;

        enemy.StateMachine.ChangeState(new DamagedState(enemy, knockbackDir));
    }

    void HandleDeath(Vector2 sourcePosition)
    {
        if (isDead)
            return;
        isDead = true;

        int knockbackDir = transform.position.x > sourcePosition.x ? 1 : -1;
        enemy.StateMachine.ChangeState(new DeathState(enemy, knockbackDir));
        Destroy(gameObject, lifetime);
    }
}
