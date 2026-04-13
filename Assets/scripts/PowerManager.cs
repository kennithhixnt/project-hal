using UnityEngine;

public class PowerManager : MonoBehaviour
{
	public static PowerManager Instance;

	[Header("Power Stats")]
	public int totalPower = 50;
	public int usedPower = 0;

	[Header("Overload Settings")]
	public bool isOverloaded = false;

	void Awake()
	{
		Instance = this;
	}

	void Update()
	{
		CheckPowerStatus();
	}

	// =========================
	// ⚡ POWER LOGIC
	// =========================

	public void AddDemand(int amount)
	{
		usedPower += amount;
		CheckPowerStatus();
	}

	public void AddPower(int amount)
	{
		totalPower += amount;
		CheckPowerStatus();
	}

	// =========================
	// 🚨 OVERLOAD SYSTEM
	// =========================

	void CheckPowerStatus()
	{
		if (usedPower > totalPower)
		{
			if (!isOverloaded) // only trigger once per overload
			{
				isOverloaded = true;

				Debug.Log("⚠ Power shortage!");

				// 🔥 GIVE HYPE FOR CHAOS
				GameManager.Instance.AddHype(2);

				// 📰 NEWS EVENT
				NewsTicker ticker = FindObjectOfType<NewsTicker>();
				if (ticker != null)
				{
					ticker.AddNews("Power grid under strain as AI expansion surges!");
				}
			}
		}
		else
		{
			isOverloaded = false;
		}
	}

	// =========================
	// 📊 OPTIONAL HELPERS
	// =========================

	public int GetAvailablePower()
	{
		return totalPower - usedPower;
	}
}