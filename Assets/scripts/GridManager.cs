using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    [Header("Grid Settings")]
    public int width = 20;
    public int height = 12;
    public float cellSize = 1f;

    [Header("Prefabs")]
    public GameObject dataCenterPrefab;
    public GameObject powerPlantPrefab;
    
    public int dataCenterCount = 0;
    
    private bool[,] occupied;

    void Awake()
    {
        Instance = this;
        occupied = new bool[width, height];
    }

    void Update()
    {
        if (GameManager.Instance.isGameOver) return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2Int gridPos = WorldToGrid(worldPos);

            TryPlace(gridPos);
        }
    }

    // =========================
    //  GRID CONVERSION
    // =========================

    Vector2Int WorldToGrid(Vector2 worldPos)
    {
        int x = Mathf.FloorToInt(worldPos.x / cellSize);
        int y = Mathf.FloorToInt(worldPos.y / cellSize);
        return new Vector2Int(x, y);
    }

    Vector2 GridToWorld(Vector2Int gridPos)
    {
        return new Vector2(gridPos.x * cellSize, gridPos.y * cellSize);
    }

    bool InBounds(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < width && pos.y >= 0 && pos.y < height;
    }

    // =========================
    //  PLACEMENT LOGIC
    // =========================

    void TryPlace(Vector2Int pos)
    {
        if (!InBounds(pos) || occupied[pos.x, pos.y])
            return;

        switch (GameManager.Instance.currentMode)
        {
            case BuildMode.DataCenter:
                PlaceDataCenter(pos);
                break;

            case BuildMode.PowerPlant:
                PlacePowerPlant(pos);
                break;

            case BuildMode.None:
                Debug.Log("No build mode selected");
                break;
        }
    }
    
    void PlaceDataCenter(Vector2Int pos)
    {
	    int cost = 200;

	    if (GameManager.Instance.SpendMoney(cost))
	    {
		    occupied[pos.x, pos.y] = true;

		    Instantiate(dataCenterPrefab, GridToWorld(pos), Quaternion.identity);

		    PowerManager.Instance.AddDemand(10);
		    MilestoneManager.Instance.AddProgress(1);

		    dataCenterCount++; // 👈 TRACK COUNT
	    }
    }
    
    void PlacePowerPlant(Vector2Int pos)
    {
        int cost = 150;

        if (GameManager.Instance.SpendMoney(cost))
        {
            occupied[pos.x, pos.y] = true;

            Instantiate(powerPlantPrefab, GridToWorld(pos), Quaternion.identity);

            PowerManager.Instance.AddPower(20);
        }
    }

    // =========================
    //  GAME STATE
    // =========================

    public bool IsFull()
    {
        foreach (bool tile in occupied)
        {
            if (!tile) return false;
        }
        return true;
    }
}