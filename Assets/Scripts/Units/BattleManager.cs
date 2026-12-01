
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    [Header("Головні вежі")]
    [SerializeField] private Tower redMainTower;
    [SerializeField] private Tower blueMainTower;

    [Header("Малі червоні вежі")]
    [SerializeField] private Tower redTopTower;
    [SerializeField] private Tower redBottomTower;

    [Header("Малі сині вежі")]
    [SerializeField] private Tower blueTopTower;
    [SerializeField] private Tower blueBottomTower;

    [Header("Інтерфейс")]
    [SerializeField] private BattleResultUI resultUI;
    [SerializeField] private BattleTimerUI timerUI;

    [Header("Керування")]
    [SerializeField] private UnitSpawner redSpawner;
    [SerializeField] private BotController botController;

    [Header("Час матчу")]
    [SerializeField] private float matchDuration = 180f;
    [SerializeField] private float overtimeDuration = 60f;
    [SerializeField] private float endDelay = 2f;

    private float timeLeft;

    private int redScore = 0;
    private int blueScore = 0;

    private bool gameEnded = false;
    private bool overtime = false;
    private bool doubleEnergy = false;

    void Start()
    {
        Time.timeScale = 1f;
        timeLeft = matchDuration;

        if (resultUI == null)
        {
            resultUI =
                FindFirstObjectByType<BattleResultUI>();
        }

        if (timerUI == null)
        {
            timerUI =
                FindFirstObjectByType<BattleTimerUI>();
        }

        if (redMainTower == null ||
            blueMainTower == null ||
            redTopTower == null ||
            redBottomTower == null ||
            blueTopTower == null ||
            blueBottomTower == null)
        {
            Debug.LogError(
                "BattleManager: підключи всі 6 веж!"
            );

            enabled = false;
            return;
        }

        UpdateInterface();
    }

    void Update()
    {
        if (gameEnded)
            return;

        // Перевіряємо головні вежі
        if (IsDestroyed(redMainTower))
        {
            EndGame(false);
            return;
        }

        if (IsDestroyed(blueMainTower))
        {
            EndGame(true);
            return;
        }

        // Оновлюємо рахунок
        UpdateScores();

        // У додатковий час перша перевага
        // за кількістю веж завершує матч
        if (overtime && redScore != blueScore)
        {
            EndGame(redScore > blueScore);
            return;
        }

        // Зменшуємо час
        timeLeft = Mathf.Max(
            0f,
            timeLeft - Time.deltaTime
        );

        // Остання хвилина
        if (!doubleEnergy && timeLeft <= 60f)
        {
            doubleEnergy = true;

            Debug.Log("DOUBLE ENERGY!");
        }

        UpdateInterface();

        if (timeLeft <= 0f)
        {
            HandleTimeExpired();
        }
    }

    private bool IsDestroyed(Tower tower)
    {
        return tower == null || !tower.IsAlive();
    }

    private void UpdateScores()
    {
        redScore = 0;
        blueScore = 0;

        // Гравець отримує очки за сині вежі
        if (IsDestroyed(blueTopTower))
            redScore++;

        if (IsDestroyed(blueBottomTower))
            redScore++;

        // Бот отримує очки за червоні вежі
        if (IsDestroyed(redTopTower))
            blueScore++;

        if (IsDestroyed(redBottomTower))
            blueScore++;
    }

    private void UpdateInterface()
    {
        if (timerUI == null)
            return;

        timerUI.UpdateTimer(
            timeLeft,
            overtime,
            doubleEnergy
        );

        timerUI.UpdateScore(
            blueScore,
            redScore
        );
    }

    private void HandleTimeExpired()
    {
        // Перемога за очками
        if (redScore != blueScore)
        {
            EndGame(redScore > blueScore);
            return;
        }

        // Починаємо додатковий час
        if (!overtime)
        {
            overtime = true;
            timeLeft = overtimeDuration;

            Debug.Log("OVERTIME!");

            UpdateInterface();
            return;
        }

        // Якщо досі нічия — порівнюємо
        // відсоток здоров'я найслабших веж
        float redHealth = GetWeakestTowerHealth(
            redMainTower,
            redTopTower,
            redBottomTower
        );

        float blueHealth = GetWeakestTowerHealth(
            blueMainTower,
            blueTopTower,
            blueBottomTower
        );

        if (Mathf.Approximately(redHealth, blueHealth))
        {
            EndDraw();
            return;
        }

        EndGame(redHealth > blueHealth);
    }

    private float GetWeakestTowerHealth(
        params Tower[] towers)
    {
        float weakest = 1f;

        foreach (Tower tower in towers)
        {
            if (IsDestroyed(tower))
                continue;

            float health =
                (float)tower.GetCurrentHealth() /
                Mathf.Max(1, tower.GetMaxHealth());

            weakest = Mathf.Min(weakest, health);
        }

        return weakest;
    }

    private void StopControls()
    {
        if (redSpawner != null)
            redSpawner.enabled = false;

        if (botController != null)
            botController.enabled = false;

        EnergySystem energy =
            GetComponent<EnergySystem>();

        if (energy != null)
            energy.enabled = false;
    }

    private void EndGame(bool victory)
    {
        if (gameEnded)
            return;

        gameEnded = true;

        StopControls();

        Debug.Log(
            victory ? "VICTORY!" : "DEFEAT!"
        );

        StartCoroutine(ShowResult(victory));
    }

    private void EndDraw()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        StopControls();

        Debug.Log("DRAW!");

        if (resultUI != null)
            resultUI.ShowDraw();

        Time.timeScale = 0f;
    }

    private IEnumerator ShowResult(bool victory)
    {
        yield return new WaitForSecondsRealtime(
            endDelay
        );

        if (resultUI != null)
            resultUI.ShowResult(victory);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public bool IsGameEnded()
    {
        return gameEnded;
    }

    public bool IsDoubleEnergy()
    {
        return doubleEnergy;
    }
}
