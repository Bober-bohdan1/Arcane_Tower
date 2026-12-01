
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class UnitSpawner : MonoBehaviour
{
    [Header("Префаби")]
    [SerializeField] private GameObject samuraiPrefab;
    [SerializeField] private GameObject archerPrefab;
    [SerializeField] private GameObject phoenixPrefab;
    [SerializeField] private GameObject oniPrefab;
    [Header("Керування")]
    [SerializeField] private bool playerControlled = true;

    [Header("Вартість юнітів")]
    [SerializeField] private int samuraiCost = 3;
    [SerializeField] private int archerCost = 4;
    [SerializeField] private int phoenixCost = 5;
    [SerializeField] private int oniCost = 6;

    [Header("Енергія")]
    [SerializeField] private EnergySystem energySystem;

    [Header("Маршрути через мости")]
    [SerializeField] private Transform[] topWaypoints;
    [SerializeField] private Transform[] bottomWaypoints;

    [Header("Ворожі вежі")]
    [SerializeField] private Tower topTower;
    [SerializeField] private Tower bottomTower;
    [SerializeField] private Tower mainTower;

    [Header("Територія")]
    [SerializeField] private Team team = Team.Red;
    [SerializeField] private float riverX = 0f;

    [SerializeField] private float arenaMinX = -25f;
    [SerializeField] private float arenaMaxX = 25f;
    [SerializeField] private float arenaMinY = -10f;
    [SerializeField] private float arenaMaxY = 10f;

    [Header("Вода")]
    [SerializeField] private LayerMask waterLayer;

    [Header("Закляття")]
    [SerializeField] private FireballSpell fireballSpell;
    [SerializeField] private int fireballCost = 4;

    [SerializeField] private HealingSpell healingSpell;
    [SerializeField] private int healingCost = 3;

    [Header("Колода")]
    [SerializeField] private CardDeck cardDeck;

    private bool fireballSelected = false;
    private bool healingSelected = false;

    private GameObject selectedPrefab;
    private int selectedCost;
    private Camera mainCamera;

    public int SelectedUnitIndex { get; private set; } = 0;

    void Awake()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (!playerControlled)
            return;
        if (Keyboard.current == null || Mouse.current == null)
            return;

        // Вибір карток
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            SelectSamurai();

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            SelectArcher();

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            SelectPhoenix();

        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            SelectOni();

        if (Keyboard.current.digit5Key.wasPressedThisFrame)
            SelectFireball();

        if (Keyboard.current.digit6Key.wasPressedThisFrame)
            SelectHealing();

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            ClearSelection();

        // Перевірка доступності картки
        if (SelectedUnitIndex != 0 &&
            cardDeck != null &&
            !cardDeck.IsCardActive(SelectedUnitIndex))
        {
            ClearSelection();
        }

        // Не реагуємо на натискання по UI
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        // Натискання на арену
        if (Mouse.current.leftButton.wasPressedThisFrame &&
            (selectedPrefab != null ||
             fireballSelected ||
             healingSelected))
        {
            if (mainCamera == null)
            {
                Debug.LogError("Main Camera не знайдено!");
                return;
            }

            Vector2 mousePosition =
                Mouse.current.position.ReadValue();

            Vector3 worldPosition =
                mainCamera.ScreenToWorldPoint(
                    new Vector3(
                        mousePosition.x,
                        mousePosition.y,
                        -mainCamera.transform.position.z
                    )
                );

            worldPosition.z = 0f;

            if (!IsInsideArena(worldPosition))
            {
                Debug.Log("Позиція поза ареною!");
                return;
            }

            if (energySystem == null)
            {
                Debug.LogError("EnergySystem не підключено!");
                return;
            }

            // Fireball
            if (fireballSelected)
            {
                if (fireballSpell == null)
                {
                    Debug.LogError("FireballSpell не підключено!");
                    return;
                }

                if (energySystem.SpendEnergy(fireballCost))
                {
                    fireballSpell.Cast(worldPosition);

                    if (cardDeck != null)
                        cardDeck.UseCard(5);

                    ClearSelection();
                }

                return;
            }

            // Heal
            if (healingSelected)
            {
                if (healingSpell == null)
                {
                    Debug.LogError("HealingSpell не підключено!");
                    return;
                }

                if (energySystem.SpendEnergy(healingCost))
                {
                    healingSpell.Cast(worldPosition);

                    if (cardDeck != null)
                        cardDeck.UseCard(6);

                    ClearSelection();
                }

                return;
            }

            // Перевірка вибраного юніта
            if (selectedPrefab == null || selectedCost <= 0)
            {
                Debug.LogWarning("Юніт не вибраний!");
                return;
            }

            bool isPhoenix = selectedPrefab == phoenixPrefab;
            bool isWater = IsWater(worldPosition);

            // Перевірка території:
            // Феніксу дозволена вода, але не ворожа суша
            if (!CanSpawn(worldPosition) &&
                !(isPhoenix && isWater))
            {
                Debug.Log("Тут не можна створювати юнітів!");
                return;
            }

            // Наземних юнітів не можна створювати на воді
            if (!isPhoenix && isWater)
            {
                Debug.Log(
                    "Наземних юнітів не можна створювати на воді!"
                );
                return;
            }

            // Перевірка маршруту до витрати енергії
            if (!isPhoenix && !HasValidGroundPath())
            {
                Debug.LogWarning(
                    "Немає налаштованого маршруту через міст!"
                );
                return;
            }

            // Створення юніта
            if (energySystem.SpendEnergy(selectedCost))
            {
                int usedCard = SelectedUnitIndex;

                SpawnUnit(selectedPrefab, worldPosition);

                if (cardDeck != null)
                    cardDeck.UseCard(usedCard);

                ClearSelection();
            }
        }
    }

    private bool IsInsideArena(Vector3 position)
    {
        return position.x >= arenaMinX &&
               position.x <= arenaMaxX &&
               position.y >= arenaMinY &&
               position.y <= arenaMaxY;
    }

    private bool CanSpawn(Vector3 position)
    {
        if (!IsInsideArena(position))
            return false;

        if (team == Team.Blue)
            return position.x < riverX;

        return position.x > riverX;
    }

    // Перевірка, чи знаходиться точка на воді
    private bool IsWater(Vector2 position)
    {
        return Physics2D.OverlapPoint(
            position,
            waterLayer
        ) != null;
    }

    private bool IsValidPath(Transform[] path)
    {
        return path != null &&
               path.Length >= 3 &&
               path[0] != null &&
               path[1] != null &&
               path[2] != null;
    }

    private bool HasValidGroundPath()
    {
        return IsValidPath(topWaypoints) ||
               IsValidPath(bottomWaypoints);
    }

    // Створення юніта
    public void SpawnUnit(GameObject prefab, Vector3 position)
    {
        if (prefab == null)
        {
            Debug.LogWarning("Prefab не призначено!");
            return;
        }

        bool isFlying = prefab == phoenixPrefab;
        bool useTopLane = true;

        // Захист від спавну наземних юнітів на воді
        if (!isFlying && IsWater(position))
        {
            Debug.LogWarning(
                "Наземного юніта не можна створити на воді!"
            );
            return;
        }

        // Визначаємо маршрут до створення юніта
        Transform[] selectedWaypoints = null;

        if (!isFlying)
        {
            bool hasTop = IsValidPath(topWaypoints);
            bool hasBottom = IsValidPath(bottomWaypoints);

            if (hasTop && hasBottom)
            {
                float topDistance = Vector2.Distance(
                    position,
                    topWaypoints[0].position
                );

                float bottomDistance = Vector2.Distance(
                    position,
                    bottomWaypoints[0].position
                );

                useTopLane = topDistance <= bottomDistance;

                selectedWaypoints = useTopLane
                    ? topWaypoints
                    : bottomWaypoints;
            }
            else if (hasTop)
            {
                useTopLane = true;
                selectedWaypoints = topWaypoints;
            }
            else if (hasBottom)
            {
                useTopLane = false;
                selectedWaypoints = bottomWaypoints;
            }
            else
            {
                Debug.LogWarning(
                    "Не налаштовано маршрути через мости!"
                );
                return;
            }
        }

        // Створюємо юніта
        GameObject newUnit = Instantiate(
            prefab,
            position,
            Quaternion.identity
        );

        EnemyMovement movement =
            newUnit.GetComponent<EnemyMovement>();

        UnitCombat combat =
            newUnit.GetComponent<UnitCombat>();

        // Налаштовуємо маршрут
        if (movement != null)
        {
            if (isFlying)
            {
                movement.ClearWaypoints();
                Debug.Log("Фенікс летить напряму");
            }
            else
            {
                movement.SetWaypoints(selectedWaypoints);

                Debug.Log(
                    useTopLane
                        ? "Обрано верхній міст"
                        : "Обрано нижній міст"
                );
            }
        }

        // Передаємо всі три вежі
        if (combat != null)
        {
            combat.SetTowers(
                topTower,
                bottomTower,
                mainTower
            );

            combat.SetLane(
                useTopLane,
                isFlying
            );
        }

        Debug.Log("Створено: " + newUnit.name);
    }

    // Самурай
    public void SelectSamurai()
    {
        if (!IsCardAvailable(1))
            return;

        ClearSelection();

        selectedPrefab = samuraiPrefab;
        selectedCost = samuraiCost;
        SelectedUnitIndex = 1;
    }

    // Лучник
    public void SelectArcher()
    {
        if (!IsCardAvailable(2))
            return;

        ClearSelection();

        selectedPrefab = archerPrefab;
        selectedCost = archerCost;
        SelectedUnitIndex = 2;
    }

    // Фенікс
    public void SelectPhoenix()
    {
        if (!IsCardAvailable(3))
            return;

        ClearSelection();

        selectedPrefab = phoenixPrefab;
        selectedCost = phoenixCost;
        SelectedUnitIndex = 3;
    }

    // Оні
    public void SelectOni()
    {
        if (!IsCardAvailable(4))
            return;

        ClearSelection();

        selectedPrefab = oniPrefab;
        selectedCost = oniCost;
        SelectedUnitIndex = 4;
    }

    // Fireball
    public void SelectFireball()
    {
        if (!IsCardAvailable(5))
            return;

        ClearSelection();

        fireballSelected = true;
        selectedCost = fireballCost;
        SelectedUnitIndex = 5;

        Debug.Log("Вибрано Fireball");
    }

    // Heal
    public void SelectHealing()
    {
        if (!IsCardAvailable(6))
            return;

        ClearSelection();

        healingSelected = true;
        selectedCost = healingCost;
        SelectedUnitIndex = 6;

        Debug.Log("Вибрано Heal");
    }

    private bool IsCardAvailable(int cardId)
    {
        if (cardDeck == null)
            return true;

        return cardDeck.IsCardActive(cardId);
    }

    public void ClearSelection()
    {
        selectedPrefab = null;
        selectedCost = 0;
        SelectedUnitIndex = 0;

        fireballSelected = false;
        healingSelected = false;
    }
}
