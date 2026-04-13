using UnityEngine;

public class PromiseButton : MonoBehaviour
{
	public int hypeCost = 5;
	public int moneyGain = 300;

	public void MakePromise()
	{
		if (GameManager.Instance.hype >= hypeCost)
		{
			GameManager.Instance.hype -= hypeCost;
			GameManager.Instance.AddMoney(moneyGain);

			NewsManager.Instance.AddNews("New AI promise made to investors.");
		}
	}
}
