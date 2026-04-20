using UnityEngine;

public enum BuildMode
{
    None,
    DataCenter,
    PowerPlant
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Resources")]
    public int money = 1000;
    public int hype = 0;

    [Header("Build Mode")]
    public BuildMode currentMode = BuildMode.None;

    [Header("Game State")]
    public bool isGameOver = false;

    [Header("Hype Settings")]
    public float hypeTickRate = 3f;
    public float hypeMultiplier = 1f;
    private float hypeTimer = 0f;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Update()
    {
        if (isGameOver) return;

        HandleHypeGeneration();

        if (GridManager.Instance != null && GridManager.Instance.IsFull())
        {
            GameOver();
        }
    }

    // =========================
    // MONEY
    // =========================

    public bool SpendMoney(int amount)
    {
        if (money >= amount)
        {
            money -= amount;
            return true;
        }

        return false;
    }

    public void AddMoney(int amount)
    {
        money += amount;

        if (money < 0)
            money = 0;
    }

    // =========================
    // HYPE
    // =========================

    public void AddHype(int amount)
    {
        hype += amount;

        if (hype < 0)
            hype = 0;
    }

    public bool SpendHype(int amount)
    {
        if (hype >= amount)
        {
            hype -= amount;
            return true;
        }

        return false;
    }

    // =========================
    // HYPE LOOP
    // =========================

    void HandleHypeGeneration()
    {
        hypeTimer += Time.deltaTime;

        if (hypeTimer >= hypeTickRate)
        {
            ProcessHypeTick();
            hypeTimer = 0f;
        }
    }

    void ProcessHypeTick()
    {
        if (GridManager.Instance == null) return;
        if (PowerManager.Instance == null) return;

        int dataCenters = GridManager.Instance.dataCenterCount;

        if (dataCenters <= 0) return;

        bool hasEnoughPower =
            PowerManager.Instance.usedPower <= PowerManager.Instance.totalPower;

        // =========================
        // ENOUGH POWER = GAIN HYPE
        // =========================
        if (hasEnoughPower)
        {
	        int hypeGain = Mathf.Max(1, Mathf.RoundToInt(dataCenters * 0.1f * hypeMultiplier));

            AddHype(hypeGain);

            Debug.Log("Hype gained: +" + hypeGain);
        }
        // =========================
        // NOT ENOUGH POWER = LOSE MONEY ONLY
        // =========================
        else
        {
            int moneyLoss = Mathf.Max(10, dataCenters * 5);
            AddMoney(-moneyLoss);

            Debug.Log("Power shortage! Losing money.");

            NewsTicker ticker = FindObjectOfType<NewsTicker>();
            if (ticker != null)
            {
                ticker.AddNews(
                    "Power shortages hit AI infrastructure. Operating costs surge."
                );
            }
        }
    }

    // =========================
    // BUILD MODE
    // =========================

    public void SelectDataCenter()
    {
        currentMode = BuildMode.DataCenter;
    }

    public void SelectPowerPlant()
    {
        currentMode = BuildMode.PowerPlant;
    }

    public void ClearBuildMode()
    {
        currentMode = BuildMode.None;
    }

    // =========================
    // GAME OVER
    // =========================

    void GameOver()
    {
        isGameOver = true;
        currentMode = BuildMode.None;

        Debug.Log("GAME OVER - No more room to build!");

        Time.timeScale = 0f;
    }
}