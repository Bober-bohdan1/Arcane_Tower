using UnityEngine;

public class FireballSpell : MonoBehaviour
{
    [Header("Налаштування Fireball")]
    [SerializeField] private int damage = 300;
    [SerializeField] private float radius = 2.5f;

    [Header("Команда, яка використовує закляття")]
    [SerializeField] private Team casterTeam = Team.Red;

    [Header("Ефект вогняної кулі")]
    [SerializeField] private GameObject fireballEffectPrefab;

    public void Cast(Vector3 position)
    {
        if (Time.timeScale == 0f)
            return;

        Collider2D[] targets =
            Physics2D.OverlapCircleAll(position, radius);

        // Звук вогняної кулі
        AudioManager.Instance?.PlayFireball();

        if (fireballEffectPrefab != null)
        {
            Instantiate(
                fireballEffectPrefab,
                position,
                Quaternion.identity
            );
        }

        foreach (Collider2D target in targets)
        {
            Enemy unit = target.GetComponentInParent<Enemy>();

            if (unit == null)
                continue;

            if (!unit.IsAlive())
                continue;

            // Не атакуємо своїх
            if (unit.GetTeam() == casterTeam)
                continue;

            unit.TakeDamage(damage);
        }

        Debug.Log("Fireball застосовано!");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            radius
        );
    }
}