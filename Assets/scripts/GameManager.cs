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
    
    [Header("Hype Generation")]
    public float hypeTickRate = 2f;
    private float hypeTimer = 0f;

    [Header("Resources")]
    public int money = 1000;
    public int hype = 0;

    [Header("Build Mode")]
    public BuildMode currentMode = BuildMode.None;

    [Header("Game State")]
    public bool isGameOver = false;

    void Awake()
    {
        // Singleton setup
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
	    HandleHypeGeneration();
	    
        // Check game over condition
        if (!isGameOver && GridManager.Instance != null && GridManager.Instance.IsFull())
        {
            GameOver();
        }
    }

    // =========================
    //  MONEY SYSTEM
    // =========================

    public bool SpendMoney(int amount)
    {
        if (money >= amount)
        {
            money -= amount;
            return true;
        }

        Debug.Log("Not enough money!");
        return false;
    }

    public void AddMoney(int amount)
    {
        money += amount;
    }

    // =========================
    //  HYPE SYSTEM
    // =========================

    public void AddHype(int amount)
    {
        hype += amount;
    }

    public bool SpendHype(int amount)
    {
        if (hype >= amount)
        {
            hype -= amount;
            return true;
        }

        Debug.Log("Not enough hype!");
        return false;
    }
    
    void HandleHypeGeneration()
    {
	    hypeTimer += Time.deltaTime;

	    if (hypeTimer >= hypeTickRate)
	    {
		    GenerateHypeFromDataCenters();
		    hypeTimer = 0f;
	    }
    }
    void GenerateHypeFromDataCenters()
    {
	    int dataCenters = GridManager.Instance.dataCenterCount;

	    if (dataCenters <= 0) return;

	    int hypeGain = Mathf.FloorToInt(Mathf.Pow(dataCenters, 1.2f));

	    AddHype(hypeGain);

	    Debug.Log("Generated Hype: " + hypeGain);
    }

    // =========================
    //  BUILD MODE SYSTEM
    // =========================

    public void SelectDataCenter()
    {
        currentMode = BuildMode.DataCenter;
        Debug.Log("Build Mode: Data Center");
    }

    public void SelectPowerPlant()
    {
        currentMode = BuildMode.PowerPlant;
        Debug.Log("Build Mode: Power Plant");
    }

    public void ClearBuildMode()
    {
        currentMode = BuildMode.None;
    }

    // =========================
    //  GAME STATE
    // =========================

    void GameOver()
    {
        isGameOver = true;
        currentMode = BuildMode.None;

        Debug.Log("GAME OVER: No space left!");

        Time.timeScale = 0f;

        // Optional: trigger UI screen here
        // FindObjectOfType<UIManager>().ShowGameOver();
    }
}