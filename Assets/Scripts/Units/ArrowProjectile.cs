
using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 12f;

    private Transform target;
    private Enemy targetUnit;
    private Tower targetTower;
    private int damage;

    public void Initialize(Enemy enemy, int attackDamage)
    {
        targetUnit = enemy;
        target = enemy.transform;
        damage = attackDamage;
    }

    public void Initialize(Tower tower, int attackDamage)
    {
        targetTower = tower;
        target = tower.transform;
        damage = attackDamage;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        if (targetUnit != null && !targetUnit.IsAlive())
        {
            Destroy(gameObject);
            return;
        }

        Vector2 direction =
            (Vector2)(target.position - transform.position);

        if (direction.sqrMagnitude <= 0.04f)
        {
            HitTarget();
            return;
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (direction.sqrMagnitude > 0.0001f)
        {
            float angle = Mathf.Atan2(
                direction.y,
                direction.x
            ) * Mathf.Rad2Deg;

            transform.rotation =
                Quaternion.Euler(0f, 0f, angle);
        }
    }

    private void HitTarget()
    {
        if (targetUnit != null && targetUnit.IsAlive())
        {
            targetUnit.TakeDamage(damage);
        }
        else if (targetTower != null)
        {
            targetTower.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
