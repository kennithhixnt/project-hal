using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    [Header("Prefabs")]
    public GameObject dataCenterPrefab;
    public GameObject powerPlantPrefab;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (GameManager.Instance.isGameOver) return;

        if (Input.GetMouseButtonDown(0))
        {
            HandleClick();
        }
    }

    void HandleClick()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (hit.collider == null) return;

        GridTile tile = hit.collider.GetComponent<GridTile>();

        if (tile == null) return;

        if (tile.occupied) return;

        TryPlace(tile);
    }

    void TryPlace(GridTile tile)
    {
        Vector3 pos = tile.transform.position;

        switch (GameManager.Instance.currentMode)
        {
            case BuildMode.DataCenter:
                PlaceDataCenter(tile, pos);
                break;

            case BuildMode.PowerPlant:
                PlacePowerPlant(tile, pos);
                break;
        }
    }

    void PlaceDataCenter(GridTile tile, Vector3 pos)
    {
        if (GameManager.Instance.SpendMoney(200))
        {
            Instantiate(dataCenterPrefab, pos, Quaternion.identity);

            tile.occupied = true;
            dataCenterCount++;

            PowerManager.Instance.AddDemand(10);
            MilestoneManager.Instance.AddProgress(1);
        }
    }

    void PlacePowerPlant(GridTile tile, Vector3 pos)
    {
        if (GameManager.Instance.SpendMoney(150))
        {
            Instantiate(powerPlantPrefab, pos, Quaternion.identity);

            tile.occupied = true;

            PowerManager.Instance.AddPower(20);
        }
    }

    public int dataCenterCount = 0;

    public bool IsFull()
    {
        GridTile[] tiles = FindObjectsOfType<GridTile>();

        foreach (GridTile tile in tiles)
        {
            if (!tile.occupied)
                return false;
        }

        return true;
    }
}