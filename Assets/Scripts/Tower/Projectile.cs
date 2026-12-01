
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private int damage = 100;

    private Transform target;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        float distance = Vector2.Distance(
            transform.position,
            target.position
        );

        if (distance < 0.1f)
        {
            Enemy enemy = target.GetComponent<Enemy>();

            if (enemy != null && enemy.IsAlive())
            {
                enemy.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}
