using UnityEngine;

public class GridTile : MonoBehaviour
{
    public bool occupied = false;
    public bool ownedByRival = false;

    private SpriteRenderer sr;

    public Color emptyColor = new Color(1f, 1f, 1f, 0.2f);
    public Color playerColor = Color.cyan;
    public Color rivalColor = Color.red;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        UpdateVisual();
    }

    void OnMouseDown()
    {
        if (GameManager.Instance == null) return;

        if (GameManager.Instance.currentMode == BuildMode.DataCenter)
        {
            TryBuildPlayerDataCenter();
        }
    }

    void TryBuildPlayerDataCenter()
    {
        // Build on empty tile
        if (!occupied)
        {
            if (GameManager.Instance.SpendMoney(100))
            {
                occupied = true;
                ownedByRival = false;

                GridManager.Instance.dataCenterCount++;
                PowerManager.Instance.usedPower += 10;

                UpdateVisual();

                if (WorldEventManager.Instance != null)
                {
	                Debug.Log("Build Event Triggered");
	                WorldEventManager.Instance.TriggerBuildEvent();
                }
                else
                {
	                Debug.Log("WorldEventManager Missing");
                }
            }
        }
        // Take over rival tile
        else if (ownedByRival)
        {
            int moneyCost = 300;
            int hypeCost = 10;

            bool paidMoney = GameManager.Instance.SpendMoney(moneyCost);
            bool paidHype = GameManager.Instance.SpendHype(hypeCost);

            if (paidMoney && paidHype)
            {
                ownedByRival = false;

                GridManager.Instance.dataCenterCount++;
                PowerManager.Instance.usedPower += 10;

                UpdateVisual();

                NewsTicker ticker = FindObjectOfType<NewsTicker>();

                if (ticker != null)
                {
                    ticker.AddNews("Corporate takeover: rival AI site acquired.");
                }
            }
        }
    }

    public void PlaceRivalCenter()
    {
        if (occupied) return;

        occupied = true;
        ownedByRival = true;

        UpdateVisual();
    }

    void UpdateVisual()
    {
        if (sr == null) return;

        if (!occupied)
            sr.color = emptyColor;
        else if (ownedByRival)
            sr.color = rivalColor;
        else
            sr.color = playerColor;
    }
}