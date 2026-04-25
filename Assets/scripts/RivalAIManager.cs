using UnityEngine;
using System.Collections.Generic;

public class RivalAIManager : MonoBehaviour
{
	public static RivalAIManager Instance;

	[Header("Expansion")]
	public float spreadRate = 8f;
	private float timer = 0f;

	void Awake()
	{
		Instance = this;
	}

	void Update()
	{
		if (GameManager.Instance == null) return;
		if (GameManager.Instance.isGameOver) return;

		timer += Time.deltaTime;

		if (timer >= spreadRate)
		{
			SpreadRival();
			timer = 0f;
		}
	}

	void SpreadRival()
	{
		GridTile[] tiles = FindObjectsOfType<GridTile>();
		List<GridTile> emptyTiles = new List<GridTile>();

		foreach (GridTile tile in tiles)
		{
			if (!tile.occupied)
				emptyTiles.Add(tile);
		}

		if (emptyTiles.Count == 0) return;

		GridTile chosenTile = emptyTiles[Random.Range(0, emptyTiles.Count)];
		chosenTile.PlaceRivalCenter();

		NewsTicker ticker = FindObjectOfType<NewsTicker>();
		if (ticker != null)
		{
			ticker.AddNews("Rival AI company opens a new data centre.");
		}
	}
}