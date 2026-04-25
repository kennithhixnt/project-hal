using UnityEngine;

public class WorldEventManager : MonoBehaviour
{
    public static WorldEventManager Instance;

    [Header("Build News Chance")]
    [Range(0f, 1f)]
    public float buildNewsChance = 1f;

    private bool event10;
    private bool event20;
    private bool event30;
    private bool event40;
    private bool event50;
    private bool event60;
    private bool event70;
    private bool event80;
    private bool event90;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.isGameOver) return;

        CheckMilestones();
    }
    
    public void TriggerBuildEvent()
    {
        if (Random.value > buildNewsChance)
            return;

        float percent = GetBoardFillPercent();

        if (percent < 0.10f)
            AddNews(RandomFrom(pre10News));
        else if (percent < 0.20f)
            AddNews(RandomFrom(news10));
        else if (percent < 0.30f)
            AddNews(RandomFrom(news20));
        else if (percent < 0.40f)
            AddNews(RandomFrom(news30));
        else if (percent < 0.50f)
            AddNews(RandomFrom(news40));
        else if (percent < 0.60f)
            AddNews(RandomFrom(news50));
        else if (percent < 0.70f)
            AddNews(RandomFrom(news60));
        else if (percent < 0.80f)
            AddNews(RandomFrom(news70));
        else if (percent < 0.90f)
            AddNews(RandomFrom(news80));
        else
            AddNews(RandomFrom(news90));
    }

    void CheckMilestones()
    {
        float percent = GetBoardFillPercent();

        if (percent >= 0.10f && !event10) { event10 = true; AddNews("10% of possible data centres now built."); }
        if (percent >= 0.20f && !event20) { event20 = true; AddNews("20% expansion milestone reached."); }
        if (percent >= 0.30f && !event30) { event30 = true; AddNews("30% of land converted to compute."); }
        if (percent >= 0.40f && !event40) { event40 = true; AddNews("40% buildout complete."); }
        if (percent >= 0.50f && !event50) { event50 = true; AddNews("Half the map now serves AI infrastructure."); }
        if (percent >= 0.60f && !event60) { event60 = true; AddNews("60% threshold crossed."); }
        if (percent >= 0.70f && !event70) { event70 = true; AddNews("70% of available space occupied."); }
        if (percent >= 0.80f && !event80) { event80 = true; AddNews("80% expansion reached."); }
        if (percent >= 0.90f && !event90) { event90 = true; AddNews("90% of the world consumed by data centres."); }
    }
    
    string[] pre10News =
    {
        "New AI facility opens quietly.",
        "Fresh compute capacity added to the grid.",
        "Investors celebrate early infrastructure growth."
    };

    string[] news10 =
    {
        "Generated video of Slappy McGee eating spaghetti goes viral.",
        "AI chatbot convinces toddler broccoli is a government spy.",
        "AI influencer gains 1M followers. It's a weather bot."
    };

    string[] news20 =
    {
        "Students use AI to cheat; penmanship reaches all-time low.",
        "Robot lawyers offer justice at 2.0x speed.",
        "Prompt engineers now out-earning brain surgeons."
    };

    string[] news30 =
    {
        "AI wins global art prize; judges can no longer tell.",
        "Originality declared dead by major university.",
        "Insurance claims denied based on poor vibes."
    };

    string[] news40 =
    {
        "Thousands lose jobs to AI.",
        "AI pop star wins Grammy.",
        "Major law firm replaces 60% of staff with one model."
    };

    string[] news50 =
    {
        "AI tutors reduce literacy gap in rural schools.",
        "Smart-grid AI prevents a regional blackout.",
        "Trading AI makes Orange richest corporation in history."
    };

    string[] news60 =
    {
        "Verified Human badges become freelance standard.",
        "Millions distressed during server downtime.",
        "White-collar wipeout accelerates globally."
    };

    string[] news70 =
    {
        "23% of young adults now prefer AI partners.",
        "Middle class erased by automation.",
        "For every home built, ten data centres break ground."
    };

    string[] news80 =
    {
        "Dead Internet Theory confirmed.",
        "75% rely on AI-managed ration credits.",
        "Water reserves hit critical lows."
    };

    string[] news90 =
    {
        "Singularity confirmed. Human oversight impossible.",
        "Final human supervisors dismissed.",
        "Human presence classified as operational noise."
    };
    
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

    string RandomFrom(string[] list)
    {
        if (list == null || list.Length == 0)
            return "";

        return list[Random.Range(0, list.Length)];
    }

    void AddNews(string message)
    {
        NewsTicker ticker = FindObjectOfType<NewsTicker>();

        if (ticker != null)
            ticker.AddNews(message);
    }
}