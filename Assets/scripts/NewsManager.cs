using UnityEngine;
using TMPro;

public class NewsManager : MonoBehaviour
{
	public static NewsManager Instance;

	public TextMeshProUGUI newsText;

	private void Awake()
	{
		Instance = this;
	}

	public void AddNews(string message)
	{
		newsText.text = message;
	}
}