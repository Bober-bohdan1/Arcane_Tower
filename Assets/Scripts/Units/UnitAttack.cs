
using UnityEngine;

public class UnitAttack : MonoBehaviour
{
    [Header("Параметри атаки")]
    [SerializeField] private int damage = 100;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 1f;

    private float attackTimer = 0f;
    private Enemy unit;

    void Awake()
    {
        unit = GetComponent<Enemy>();
    }

    void Update()
    {
        if (unit == null || !unit.IsAlive())
        {
            return;
        }

        attackTimer -= Time.deltaTime;

        Enemy target = FindClosestEnemy();

        if (target != null && attackTimer <= 0f)
        {
            target.TakeDamage(damage);

            Debug.Log(gameObject.name + " атакує " + target.name);

            attackTimer = attackCooldown;
        }
    }

    public Enemy FindClosestEnemy()
    {
        if (unit == null)
        {
            return null;
        }

        Collider2D[] colliders =
            Physics2D.OverlapCircleAll(transform.position, attackRange);

        Enemy closestEnemy = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D collider in colliders)
        {
            Enemy enemy = collider.GetComponent<Enemy>();

            if (enemy == null ||
                enemy == unit ||
                !enemy.IsAlive() ||
                enemy.GetTeam() == unit.GetTeam())
            {
                continue;
            }

            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }

        return closestEnemy;
    }
}
