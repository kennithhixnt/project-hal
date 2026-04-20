using UnityEngine;

public class InvestorManager : MonoBehaviour
{
	public static InvestorManager Instance;

	void Awake()
	{
		Instance = this;
	}

	// =========================
	// SMALL PROMISE
	// =========================
	public void MakeSmallPromise()
	{
		int baseMoney = 300;

		int hype = GameManager.Instance.hype;
		int bonus = Mathf.RoundToInt(hype * 2f);

		int moneyGain = baseMoney + bonus;

		GameManager.Instance.AddMoney(moneyGain);

		FindObjectOfType<NewsTicker>().AddNews(
			"AI promises breakthrough in disease research."
		);
	}

	// =========================
	// MEDIUM PROMISE
	// =========================
	public void MakeMediumPromise()
	{
		int baseMoney = 800;

		int hype = GameManager.Instance.hype;
		int bonus = Mathf.RoundToInt(hype * 4f);

		int moneyGain = baseMoney + bonus;

		GameManager.Instance.AddMoney(moneyGain);

		FindObjectOfType<NewsTicker>().AddNews(
			"AI expected to revolutionize industries."
		);
	}

	// =========================
	// BIG PROMISE
	// =========================
	public void MakeBigPromise()
	{
		int baseMoney = 2000;

		int hype = GameManager.Instance.hype;
		int bonus = Mathf.RoundToInt(hype * 8f);

		int moneyGain = baseMoney + bonus;

		GameManager.Instance.AddMoney(moneyGain);

		FindObjectOfType<NewsTicker>().AddNews(
			"Corporations plan mass workforce replacement with AI."
		);
	}
}