using UnityEngine;

public class MilestoneManager : MonoBehaviour
{
	public static MilestoneManager Instance;

	private int progress = 0;
	private int nextMilestone = 5;

	private void Awake()
	{
		Instance = this;
	}

	public void AddProgress(int amount)
	{
		progress += amount;

		if (progress >= nextMilestone)
		{
			TriggerMilestone();
		}
	}

	void TriggerMilestone()
	{
		int hypeReward = nextMilestone * 2;

		GameManager.Instance.AddHype(hypeReward);

		nextMilestone += 5;

		FindObjectOfType<NewsTicker>().AddNews("AI breakthrough boosts investor confidence!");
	}
}
