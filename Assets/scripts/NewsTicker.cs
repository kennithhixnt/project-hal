using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class NewsTicker : MonoBehaviour
{
	public TextMeshProUGUI newsText;
	public float speed = 200f;

	private Queue<string> queue = new Queue<string>();
	private bool running = false;
	private RectTransform rt;

	void Start()
	{
		AddNews("TEST MESSAGE MOVING ACROSS SCREEN");
	}
	void Awake()
	{
		rt = newsText.GetComponent<RectTransform>();
	}

	public void AddNews(string msg)
	{
		queue.Enqueue(msg);

		if (!running)
			StartCoroutine(RunTicker());
	}

	IEnumerator RunTicker()
	{
		running = true;

		while (queue.Count > 0)
		{
			string msg = queue.Dequeue();
			newsText.text = msg;

			
			rt.anchoredPosition = new Vector2(Screen.width, rt.anchoredPosition.y);

			float textWidth = newsText.preferredWidth;

			while (rt.anchoredPosition.x > -textWidth - 50f)
			{
				rt.anchoredPosition -= new Vector2(speed * Time.deltaTime, 0);
				yield return null;
			}

			yield return new WaitForSeconds(0.2f);
		}

		running = false;
	}
}