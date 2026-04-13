using UnityEngine;

public class InvestorManager : MonoBehaviour
{
	public static InvestorManager Instance;

	void Awake()
	{
		Instance = this;
	}

	// BASIC PROMISE
	public void MakeSmallPromise()
	{
		int hypeCost = 5;
		int moneyGain = 300;

		if (GameManager.Instance.SpendHype(hypeCost))
		{
			GameManager.Instance.AddMoney(moneyGain);

			FindObjectOfType<NewsTicker>().AddNews("AI promises breakthrough in disease research.");
		}
	}

	// MID PROMISE
	public void MakeMediumPromise()
	{
		int hypeCost = 10;
		int moneyGain = 800;

		if (GameManager.Instance.SpendHype(hypeCost))
		{
			GameManager.Instance.AddMoney(moneyGain);

			FindObjectOfType<NewsTicker>().AddNews("AI expected to revolutionize industries.");
		}
	}

	// DANGEROUS PROMISE
	public void MakeBigPromise()
	{
		int hypeCost = 20;
		int moneyGain = 2000;

		if (GameManager.Instance.SpendHype(hypeCost))
		{
			GameManager.Instance.AddMoney(moneyGain);

			FindObjectOfType<NewsTicker>().AddNews("Corporations plan mass workforce replacement with AI.");
		}
	}
}