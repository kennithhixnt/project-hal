using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
	public TextMeshProUGUI moneyText;
	public TextMeshProUGUI hypeText;

	void Update()
	{
		moneyText.text = "Money: $" + GameManager.Instance.money;
		hypeText.text = "Hype: " + GameManager.Instance.hype;
	}
}