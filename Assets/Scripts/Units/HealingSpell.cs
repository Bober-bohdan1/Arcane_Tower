using UnityEngine;
using System.Collections.Generic;

public class HealingSpell : MonoBehaviour
{
    [Header("Налаштування Heal")]
    [SerializeField] private int healAmount = 300;
    [SerializeField] private float radius = 2.5f;

    [Header("Команда")]
    [SerializeField] private Team casterTeam = Team.Red;

    [Header("Ефект лікування")]
    [SerializeField] private GameObject healingEffectPrefab;

    public void Cast(Vector3 position)
    {
        if (Time.timeScale == 0f)
            return;

        Collider2D[] targets =
            Physics2D.OverlapCircleAll(position, radius);

        HashSet<Enemy> healedUnits = new HashSet<Enemy>();

        // Звук закляття лікування
        AudioManager.Instance?.PlayHealing();

        foreach (Collider2D target in targets)
        {
            Enemy unit = target.GetComponentInParent<Enemy>();

            if (unit == null)
                continue;

            if (!unit.IsAlive())
                continue;

            // Лікуємо тільки союзників
            if (unit.GetTeam() != casterTeam)
                continue;

            // Не лікуємо одного юніта двічі
            if (!healedUnits.Add(unit))
                continue;

            unit.Heal(healAmount);
        }

        // Відтворення ефекту лікування
        if (healingEffectPrefab != null)
        {
            Instantiate(
                healingEffectPrefab,
                position,
                Quaternion.identity
            );
        }

        Debug.Log(
            "Heal застосовано! Вилікувано юнітів: " +
            healedUnits.Count
        );
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            transform.position,
            radius
        );
    }
}