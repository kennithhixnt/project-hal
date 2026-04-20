using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
	public static MusicManager Instance;

	[Header("Tracks")]
	public AudioClip earlyTrack;
	public AudioClip midTrack;
	public AudioClip lateTrack;

	private AudioSource audioSource;
	private AudioClip currentTrack;

	void Awake()
	{
		Instance = this;
		audioSource = GetComponent<AudioSource>();
	}

	void Start()
	{
		PlayTrack(earlyTrack);
	}

	void Update()
	{
		UpdateMusic();
	}

	void UpdateMusic()
	{
		if (GridManager.Instance == null) return;

		float fillPercent = GetBoardFillPercent();

		if (fillPercent < 0.33f)
		{
			PlayTrack(earlyTrack);
		}
		else if (fillPercent < 0.66f)
		{
			PlayTrack(midTrack);
		}
		else
		{
			PlayTrack(lateTrack);
		}
	}

	float GetBoardFillPercent()
	{
		GridTile[] tiles = FindObjectsOfType<GridTile>();

		if (tiles.Length == 0) return 0f;

		int occupiedCount = 0;

		foreach (GridTile tile in tiles)
		{
			if (tile.occupied)
				occupiedCount++;
		}

		return (float)occupiedCount / tiles.Length;
	}

	void PlayTrack(AudioClip newTrack)
	{
		if (newTrack == null) return;
		if (currentTrack == newTrack) return;

		currentTrack = newTrack;
		audioSource.clip = newTrack;
		audioSource.loop = true;
		audioSource.Play();
	}
}