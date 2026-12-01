
using UnityEngine;

[RequireComponent(typeof(UnitStats))]
public class EnemyMovement : MonoBehaviour
{
    [Header("Маршрут")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float waypointDistance = 0.2f;

    [Header("Перешкоди")]
    [SerializeField] private LayerMask waterLayer;
    [SerializeField] private float waterCheckRadius = 0.08f;

    private int currentPoint = 0;

    private UnitCombat combat;
    private UnitStats stats;
    private Enemy unit;
    private UnitAnimation unitAnimation;

    void Awake()
    {
        combat = GetComponent<UnitCombat>();
        stats = GetComponent<UnitStats>();
        unit = GetComponent<Enemy>();
        unitAnimation = GetComponent<UnitAnimation>();
    }

    public void SetWaypoints(Transform[] newWaypoints)
    {
        waypoints = newWaypoints;
        currentPoint = 0;
    }

    public void ClearWaypoints()
    {
        waypoints = null;
        currentPoint = 0;
    }

    public bool HasFinishedWaypoints()
    {
        return waypoints == null ||
               currentPoint >= waypoints.Length;
    }

    // Чи пройшов юніт перші дві точки
    public bool HasCrossedBridge()
    {
        return waypoints == null ||
               currentPoint >= Mathf.Min(2, waypoints.Length);
    }

    // Перевірка дозволу атакувати вежу
    public bool CanAttackTower()
    {
        if (combat == null)
            return false;

        if (combat.IsFlying())
            return true;

        if (!HasCrossedBridge())
            return false;

        // Після мосту можна атакувати малу вежу
        if (combat.HasAliveLaneTower())
            return true;

        // Головну вежу атакуємо після третьої точки
        return HasFinishedWaypoints();
    }

    void Update()
    {
        if (combat == null ||
            unit == null ||
            !unit.IsAlive())
        {
            SetWalking(false);
            return;
        }

        // Зупиняємося перед доступним ворогом
        if (combat.FindClosestEnemy() != null)
        {
            SetWalking(false);
            return;
        }

        // Фенікс ігнорує маршрути
        if (combat.IsFlying())
        {
            MoveToTower();
            return;
        }

        // Етап 1: проходимо міст
        if (!HasCrossedBridge())
        {
            MoveToWaypoint();
            return;
        }

        // Етап 2: рухаємося до малої вежі
        // та атакуємо її до знищення
        if (combat.HasAliveLaneTower())
        {
            MoveToTower();
            return;
        }

        // Етап 3: після знищення малої вежі
        // проходимо третю точку
        if (!HasFinishedWaypoints())
        {
            MoveToWaypoint();
            return;
        }

        // Етап 4: рухаємося до головної вежі
        MoveToTower();
    }

    private void MoveToWaypoint()
    {
        if (HasFinishedWaypoints())
            return;

        Transform point = waypoints[currentPoint];

        if (point == null)
        {
            currentPoint++;
            SetWalking(false);
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            point.position
        );

        if (distance <= waypointDistance)
        {
            currentPoint++;
            SetWalking(false);
            return;
        }

        MoveTo(point.position);
    }

    private void MoveToTower()
    {
        if (combat.IsTowerInRange())
        {
            SetWalking(false);
            return;
        }

        Tower tower = combat.GetTargetTower();

        if (tower != null)
        {
            MoveTo(tower.transform.position);
        }
        else
        {
            SetWalking(false);
        }
    }

    private void MoveTo(Vector3 destination)
    {
        Vector2 currentPosition = transform.position;

        Vector2 nextPosition = Vector2.MoveTowards(
            currentPosition,
            destination,
            stats.MoveSpeed * Time.deltaTime
        );

        // Наземні юніти не можуть заходити у воду
        if (!combat.IsFlying())
        {
            Collider2D water = Physics2D.OverlapCircle(
                nextPosition,
                waterCheckRadius,
                waterLayer
            );

            if (water != null)
            {
                SetWalking(false);
                return;
            }
        }

        bool isMoving =
            (nextPosition - currentPosition).sqrMagnitude >
            0.000001f;

        transform.position = new Vector3(
            nextPosition.x,
            nextPosition.y,
            transform.position.z
        );

        SetWalking(isMoving);
    }

    private void SetWalking(bool walking)
    {
        if (unitAnimation != null)
        {
            unitAnimation.SetWalking(walking);
        }
    }
}
