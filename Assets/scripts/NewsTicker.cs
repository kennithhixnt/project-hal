using UnityEngine;
using TMPro;

public class NewsTicker : MonoBehaviour
{
	public TextMeshProUGUI tickerText;
	public float scrollSpeed = 100f;

	private string currentMessage = "";

	void Update()
	{
		tickerText.rectTransform.anchoredPosition += Vector2.left * scrollSpeed * Time.deltaTime;

		if (tickerText.rectTransform.anchoredPosition.x < -2000)
		{
			ResetPosition();
		}
	}

	public void AddNews(string message)
	{
		currentMessage = message;
		tickerText.text = message;
		ResetPosition();
	}

	void ResetPosition()
	{
		tickerText.rectTransform.anchoredPosition = new Vector2(1000, tickerText.rectTransform.anchoredPosition.y);
	}
}
