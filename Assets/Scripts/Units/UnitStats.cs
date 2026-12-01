
using UnityEngine;

public class UnitStats : MonoBehaviour
{
    [Header("Основні характеристики")]
    [SerializeField] private int maxHealth = 500;
    [SerializeField] private int damage = 100;

    [Header("Рух")]
    [SerializeField] private float moveSpeed = 2f;

    [Header("Атака")]
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 1f;

    public int MaxHealth => maxHealth;
    public int Damage => damage;
    public float MoveSpeed => moveSpeed;
    public float AttackRange => attackRange;
    public float AttackCooldown => attackCooldown;
}
