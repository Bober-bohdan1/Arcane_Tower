
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(UnitStats))]
public class Enemy : MonoBehaviour
{
    [Header("Команда")]
    [SerializeField] private Team team = Team.Red;

    [Header("Тип юніта")]
    [SerializeField] private bool isFlying = false;

    [Header("Анімація смерті")]
    [SerializeField] private float deathDelay = 1f;

    private UnitStats stats;
    private UnitAnimation unitAnimation;

    private int currentHealth;
    private bool isDead = false;

    void Awake()
    {
        stats = GetComponent<UnitStats>();
        unitAnimation = GetComponent<UnitAnimation>();

        currentHealth = stats.MaxHealth;
    }

    // Отримання шкоди
    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        Debug.Log(
            gameObject.name + " має " +
            currentHealth + " HP"
        );

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Лікування
    public void Heal(int hp)
    {
        if (hp <= 0 || isDead)
            return;

        currentHealth = Mathf.Min(
            currentHealth + hp,
            stats.MaxHealth
        );
    }

    // Перевірка, чи живий юніт
    public bool IsAlive()
    {
        return !isDead && currentHealth > 0;
    }

    // Отримання команди
    public Team GetTeam()
    {
        return team;
    }

    // Перевірка, чи літає юніт
    public bool IsFlying()
    {
        return isFlying;
    }

    // Смерть юніта
    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log(gameObject.name + " загинув!");

        // Запускаємо анімацію смерті
        if (unitAnimation != null)
        {
            unitAnimation.PlayDeath();
        }

        // Видаляємо після завершення анімації
        Destroy(gameObject, deathDelay);
    }

    void Update()
    {
        // Тимчасовий тест шкоди клавішею K
        if (Keyboard.current != null &&
            Keyboard.current.kKey.wasPressedThisFrame)
        {
            TakeDamage(100);
        }
    }
    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return stats.MaxHealth;
    }
}
