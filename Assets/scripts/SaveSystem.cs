using UnityEngine;
using System.IO;

public class SaveSystem : MonoBehaviour
{
	string path;

	void Start()
	{
		path = Application.persistentDataPath + "/save.json";
	}

	public void SaveGame()
	{
		SaveData data = new SaveData();
		data.money = GameManager.Instance.money;
		data.hype = GameManager.Instance.hype;

		string json = JsonUtility.ToJson(data);
		File.WriteAllText(path, json);

		Debug.Log("Game Saved");
	}

	public void LoadGame()
	{
		if (File.Exists(path))
		{
			string json = File.ReadAllText(path);
			SaveData data = JsonUtility.FromJson<SaveData>(json);

			GameManager.Instance.money = data.money;
			GameManager.Instance.hype = data.hype;

			Debug.Log("Game Loaded");
		}
	}
}