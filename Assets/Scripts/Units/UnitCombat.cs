
using UnityEngine;

[RequireComponent(typeof(UnitStats))]
public class UnitCombat : MonoBehaviour
{
    public enum AttackSoundType
    {
        Samurai,
        Archer,
        Phoenix,
        Oni
    }

    [Header("Вежі")]
    [SerializeField] private Tower topTower;
    [SerializeField] private Tower bottomTower;
    [SerializeField] private Tower mainTower;

    [Header("Маршрут")]
    [SerializeField] private bool useTopLane = true;
    [SerializeField] private bool isFlying = false;

    [Header("Тип атаки")]
    [SerializeField] private bool canAttackAir = false;

    [Header("Дальня атака")]
    [SerializeField] private ArrowProjectile arrowPrefab;
    [SerializeField] private Transform shootPoint;

    [Header("Звук атаки")]
    [SerializeField]
    private AttackSoundType attackSound =
        AttackSoundType.Samurai;

    private Enemy unit;
    private UnitStats stats;
    private UnitAnimation unitAnimation;
    private EnemyMovement movement;

    private float attackTimer = 0f;

    void Awake()
    {
        unit = GetComponent<Enemy>();
        stats = GetComponent<UnitStats>();
        unitAnimation = GetComponent<UnitAnimation>();
        movement = GetComponent<EnemyMovement>();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (unit == null || !unit.IsAlive())
            return;

        attackTimer -= Time.deltaTime;

        // Пріоритет — ворожі юніти
        Enemy enemy = FindClosestEnemy();

        if (enemy != null)
        {
            if (attackTimer <= 0f)
            {
                Attack(enemy);
                ResetAttackTimer();
            }

            return;
        }

        // Перевіряємо поточний етап маршруту
        if (!isFlying &&
            movement != null &&
            !movement.CanAttackTower())
        {
            return;
        }

        // Атака ворожої вежі
        Tower tower = GetTargetTower();

        if (tower != null &&
            IsTowerInRange() &&
            attackTimer <= 0f)
        {
            Attack(tower);
            ResetAttackTimer();
        }
    }

    private void ResetAttackTimer()
    {
        attackTimer = Mathf.Max(
            0.01f,
            stats.AttackCooldown
        );
    }

    public bool IsFlying()
    {
        return isFlying;
    }

    public bool CanAttackAir()
    {
        return canAttackAir;
    }

    // Відтворення звуку відповідного юніта
    private void PlayAttackSound()
    {
        if (AudioManager.Instance == null)
            return;

        switch (attackSound)
        {
            case AttackSoundType.Samurai:
                AudioManager.Instance.PlaySwordAttack();
                break;

            case AttackSoundType.Archer:
                AudioManager.Instance.PlayArrowAttack();
                break;

            case AttackSoundType.Phoenix:
                AudioManager.Instance.PlayPhoenixAttack();
                break;

            case AttackSoundType.Oni:
                AudioManager.Instance.PlayOniAttack();
                break;
        }
    }

    private void Attack(Enemy enemy)
    {
        if (enemy == null || !enemy.IsAlive())
            return;

        // Самурай та Оні не атакують Фенікса
        if (enemy.IsFlying() && !canAttackAir)
            return;

        if (unitAnimation != null)
            unitAnimation.PlayAttack();

        if (arrowPrefab != null)
        {
            ArrowProjectile arrow = CreateArrow();

            if (arrow != null)
            {
                arrow.Initialize(enemy, stats.Damage);
                PlayAttackSound();
            }
        }
        else
        {
            PlayAttackSound();
            enemy.TakeDamage(stats.Damage);
        }
    }

    private void Attack(Tower tower)
    {
        if (tower == null || !tower.IsAlive())
            return;

        if (unitAnimation != null)
            unitAnimation.PlayAttack();

        if (arrowPrefab != null)
        {
            ArrowProjectile arrow = CreateArrow();

            if (arrow != null)
            {
                arrow.Initialize(tower, stats.Damage);
                PlayAttackSound();
            }
        }
        else
        {
            PlayAttackSound();
            tower.TakeDamage(stats.Damage);
        }
    }

    private ArrowProjectile CreateArrow()
    {
        Vector3 spawnPosition = shootPoint != null
            ? shootPoint.position
            : transform.position;

        return Instantiate(
            arrowPrefab,
            spawnPosition,
            Quaternion.identity
        );
    }

    public Enemy FindClosestEnemy()
    {
        if (unit == null || !unit.IsAlive())
            return null;

        Collider2D[] colliders =
            Physics2D.OverlapCircleAll(
                transform.position,
                stats.AttackRange
            );

        Enemy closest = null;
        float minDistance = Mathf.Infinity;

        foreach (Collider2D collider in colliders)
        {
            Enemy enemy =
                collider.GetComponentInParent<Enemy>();

            if (enemy == null ||
                enemy == unit ||
                !enemy.IsAlive() ||
                enemy.GetTeam() == unit.GetTeam())
            {
                continue;
            }

            // Ігноруємо повітряні цілі,
            // якщо юніт не може їх атакувати
            if (enemy.IsFlying() && !canAttackAir)
            {
                continue;
            }

            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < minDistance)
            {
                minDistance = distance;
                closest = enemy;
            }
        }

        return closest;
    }

    // Перевіряємо, чи мала вежа ще жива
    public bool HasAliveLaneTower()
    {
        Tower laneTower = useTopLane
            ? topTower
            : bottomTower;

        return IsEnemyTower(laneTower);
    }

    public Tower GetTargetTower()
    {
        if (unit == null || !unit.IsAlive())
            return null;

        Tower laneTower = useTopLane
            ? topTower
            : bottomTower;

        // Наземний юніт атакує свою лінію
        if (!isFlying)
        {
            if (IsEnemyTower(laneTower))
                return laneTower;
        }
        else
        {
            // Фенікс вибирає найближчу малу вежу
            Tower closest = null;
            float minDistance = Mathf.Infinity;

            foreach (Tower tower in new[]
            {
                topTower,
                bottomTower
            })
            {
                if (!IsEnemyTower(tower))
                    continue;

                float distance = Vector2.Distance(
                    transform.position,
                    tower.transform.position
                );

                if (distance < minDistance)
                {
                    minDistance = distance;
                    closest = tower;
                }
            }

            if (closest != null)
                return closest;
        }

        // Якщо мала вежа знищена,
        // вибираємо головну
        return IsEnemyTower(mainTower)
            ? mainTower
            : null;
    }

    private bool IsEnemyTower(Tower tower)
    {
        return tower != null &&
               tower.IsAlive() &&
               unit != null &&
               tower.GetTeam() != unit.GetTeam();
    }

    public bool IsTowerInRange()
    {
        if (unit == null || !unit.IsAlive())
            return false;

        if (!isFlying &&
            movement != null &&
            !movement.CanAttackTower())
        {
            return false;
        }

        Tower tower = GetTargetTower();

        if (tower == null)
            return false;

        float distance = Vector2.Distance(
            transform.position,
            tower.transform.position
        );

        return distance <= stats.AttackRange;
    }

    public bool IsAttacking()
    {
        if (unit == null || !unit.IsAlive())
            return false;

        return FindClosestEnemy() != null ||
               IsTowerInRange();
    }

    public void SetTowers(
        Tower newTopTower,
        Tower newBottomTower,
        Tower newMainTower
    )
    {
        topTower = newTopTower;
        bottomTower = newBottomTower;
        mainTower = newMainTower;
    }

    public void SetLane(bool topLane, bool flying)
    {
        useTopLane = topLane;
        isFlying = flying;
    }
}
