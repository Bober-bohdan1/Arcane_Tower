
using System.Collections;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [Header("Здоров'я")]
    [SerializeField] private int maxHealth = 3000;
    private int currentHealth;

    [Header("Атака")]
    [SerializeField] private float attackRange = 5f;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Снаряд")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;

    [Header("Команда")]
    [SerializeField] private Team team = Team.Blue;

    [Header("Анімація")]
    [SerializeField] private Animator towerAnimator;
    [SerializeField] private float deathAnimationDuration = 1f;

    private float attackTimer = 0f;
    private bool isDestroyed = false;

    void Awake()
    {
        currentHealth = maxHealth;

        if (towerAnimator == null)
        {
            towerAnimator = GetComponent<Animator>();
        }
    }

    public Team GetTeam()
    {
        return team;
    }

    // Перевірка, чи вежа ще жива
    public bool IsAlive()
    {
        return !isDestroyed && currentHealth > 0;
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (!IsAlive())
            return;

        attackTimer -= Time.deltaTime;

        Enemy target = FindEnemies();

        if (target != null && attackTimer <= 0f)
        {
            Shoot(target);
            attackTimer = attackCooldown;
        }
    }

    public void TakeDamage(int damage)
    {
        if (!IsAlive() || damage <= 0)
            return;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        Debug.Log(
            gameObject.name +
            " отримала " + damage +
            " шкоди! Залишилося HP: " +
            currentHealth
        );

        if (currentHealth <= 0)
        {
            DestroyTower();
        }
    }

    public void Heal(int hp)
    {
        if (hp <= 0 || !IsAlive())
            return;

        currentHealth = Mathf.Min(
            currentHealth + hp,
            maxHealth
        );

        Debug.Log(
            gameObject.name +
            " має " + currentHealth + " HP"
        );
    }

    private void DestroyTower()
    {
        if (isDestroyed)
            return;

        isDestroyed = true;

        Debug.Log(gameObject.name + " знищена!");

        // Звук руйнування вежі
        AudioManager.Instance?.PlayTowerDestroy();

        // Запускаємо анімацію смерті
        if (towerAnimator != null)
        {
            towerAnimator.SetTrigger("Death");
        }

        // Вимикаємо колайдери знищеної вежі,
        // щоб вона не блокувала юнітів
        Collider2D[] colliders =
            GetComponentsInChildren<Collider2D>();

        foreach (Collider2D collider in colliders)
        {
            collider.enabled = false;
        }

        // Видаляємо вежу після анімації
        StartCoroutine(DestroyAfterAnimation());
    }

    private IEnumerator DestroyAfterAnimation()
    {
        yield return new WaitForSeconds(
            Mathf.Max(0f, deathAnimationDuration)
        );

        Destroy(gameObject);
    }

    private Enemy FindEnemies()
    {
        Collider2D[] colliders =
            Physics2D.OverlapCircleAll(
                transform.position,
                attackRange
            );

        Enemy closestEnemy = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D collider in colliders)
        {
            Enemy enemy =
                collider.GetComponentInParent<Enemy>();

            if (enemy != null &&
                enemy.IsAlive() &&
                enemy.GetTeam() != team)
            {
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
        }

        return closestEnemy;
    }

    private void Shoot(Enemy enemy)
    {
        if (!IsAlive() ||
            enemy == null ||
            !enemy.IsAlive())
        {
            return;
        }

        if (projectilePrefab == null)
        {
            Debug.LogError(
                gameObject.name +
                ": Projectile Prefab не підключено!"
            );
            return;
        }

        if (firePoint == null)
        {
            Debug.LogError(
                gameObject.name +
                ": Fire Point не підключено!"
            );
            return;
        }

        GameObject projectileObject = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        Projectile projectile =
            projectileObject.GetComponent<Projectile>();

        if (projectile == null)
        {
            Debug.LogError(
                "На Projectile Prefab немає компонента Projectile!"
            );

            Destroy(projectileObject);
            return;
        }

        projectile.SetTarget(enemy.transform);

        // Звук пострілу вежі
        AudioManager.Instance?.PlayTowerShot();
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }
}
