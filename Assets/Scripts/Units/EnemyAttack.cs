
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Вежі")]
    [SerializeField] private Tower sideTower;
    [SerializeField] private Tower mainTower;

    [Header("Параметри атаки")]
    [SerializeField] private int damage = 100;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 1f;
    private UnitAttack unitAttack;
    private float attackTimer = 0f;
    void Awake()
    {
        unitAttack = GetComponent<UnitAttack>();
    }
    public Tower GetTargetTower()
    {
        Enemy unit = GetComponent<Enemy>();

        if (unit == null)
        {
            return null;
        }

        Team myTeam = unit.GetTeam();

        if (sideTower != null && sideTower.GetTeam() != myTeam)
        {
            return sideTower;
        }

        if (mainTower != null && mainTower.GetTeam() != myTeam)
        {
            return mainTower;
        }

        return null;
    }

    public bool IsInAttackRange()
    {
        Tower target = GetTargetTower();

        if (target == null)
        {
            return false;
        }

        float distance = Vector2.Distance(
            transform.position,
            target.transform.position
        );

        return distance <= attackRange;
    }

    void Update()
    {
        attackTimer -= Time.deltaTime;

        if (unitAttack != null &&
            unitAttack.FindClosestEnemy() != null)
        {
            return;
        }

        Tower target = GetTargetTower();

        if (target == null)
        {
            return;
        }

        if (IsInAttackRange() && attackTimer <= 0f)
        {
            target.TakeDamage(damage);

            Debug.Log(gameObject.name + " атакує " + target.name);

            attackTimer = attackCooldown;
        }
    }
}
