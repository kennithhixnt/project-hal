using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PromiseManager : MonoBehaviour
{
    public static PromiseManager Instance;

    [Header("UI")]
    public GameObject promisePanel;
    public TextMeshProUGUI promiseText;
    public Button acceptButton;
    public Button declineButton;

    [Header("Timing")]
    public float minTime = 15f;
    public float maxTime = 35f;

    private float timer;
    private float nextSpawnTime;

    private string currentPromise;

    private int hypeCost;
    private int currentReward;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        promisePanel.SetActive(false);
        SetNextTimer();

        acceptButton.onClick.AddListener(AcceptPromise);
        declineButton.onClick.AddListener(DeclinePromise);
    }

    void Update()
    {
        if (GameManager.Instance.isGameOver) return;

        timer += Time.deltaTime;

        if (timer >= nextSpawnTime && !promisePanel.activeSelf)
        {
            ShowRandomPromise();
        }
    }

    void SetNextTimer()
    {
        timer = 0f;
        nextSpawnTime = Random.Range(minTime, maxTime);
    }

    // =========================
    // PROMISE GENERATION
    // =========================

    void ShowRandomPromise()
    {
        float fill = GetBoardFillPercent();

        currentPromise = GeneratePromise(fill);
        hypeCost = GenerateHypeCost(fill);
        currentReward = GenerateReward(fill, hypeCost);

        promiseText.text =
            currentPromise +
            "\n\nHype Cost: " + hypeCost +
            "\nReward: $" + currentReward;

        promisePanel.SetActive(true);
    }

    string GeneratePromise(float fill)
    {
        int hype = GameManager.Instance.hype;

        if (fill < 0.33f)
        {
            string[] early =
            {
                "Promise AI improves healthcare diagnostics.",
                "Promise AI assists education systems.",
                "Promise AI increases accessibility tools."
            };

            return early[Random.Range(0, early.Length)];
        }
        else if (fill < 0.66f)
        {
            string[] mid =
            {
                "Promise AI automates office workflows.",
                "Promise AI boosts corporate productivity.",
                "Promise AI replaces customer service roles."
            };

            return mid[Random.Range(0, mid.Length)];
        }
        else
        {
            string[] late =
            {
                "Promise AI replaces large portions of workforce.",
                "Promise AI enables elite cognitive augmentation.",
                "Promise AI dominates global economic systems."
            };

            return late[Random.Range(0, late.Length)];
        }
    }

    int GenerateHypeCost(float fill)
    {
        // More advanced game = more hype required
        return Mathf.RoundToInt(8 + (fill * 30f));
    }

    int GenerateReward(float fill, int hypeSpent)
    {
        int baseReward = 200 + Mathf.RoundToInt(fill * 600f);
        int hypeMultiplier = hypeSpent * 20;

        return baseReward + hypeMultiplier;
    }

    float GetBoardFillPercent()
    {
        GridTile[] tiles = FindObjectsOfType<GridTile>();

        if (tiles.Length == 0) return 0f;

        int occupied = 0;

        foreach (GridTile tile in tiles)
        {
            if (tile.occupied)
                occupied++;
        }

        return (float)occupied / tiles.Length;
    }

    // =========================
    // BUTTONS
    // =========================

    public void AcceptPromise()
    {
        // REQUIRE hype
        if (GameManager.Instance.hype < hypeCost)
        {
            NewsTicker t = FindObjectOfType<NewsTicker>();
            if (t != null)
                t.AddNews("Not enough hype to support investor promise!");

            return;
        }

        // SPEND hype
        GameManager.Instance.AddHype(-hypeCost);

        // REWARD money
        GameManager.Instance.AddMoney(currentReward);

        NewsTicker ticker = FindObjectOfType<NewsTicker>();
        if (ticker != null)
        {
            ticker.AddNews("Investor promise funded with high expectations.");
        }

        ClosePromise();
    }

    public void DeclinePromise()
    {
        GameManager.Instance.AddHype(-5);

        NewsTicker ticker = FindObjectOfType<NewsTicker>();
        if (ticker != null)
        {
            ticker.AddNews("CEO rejected investor proposal.");
        }

        ClosePromise();
    }

    void ClosePromise()
    {
        promisePanel.SetActive(false);
        SetNextTimer();
    }
}