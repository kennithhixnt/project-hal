using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PowerUI : MonoBehaviour
{
    [Header("UI References")]
    public Slider powerBar;
    public TextMeshProUGUI powerText;
    public Image fillImage;

    [Header("Colors")]
    public Color normalColor = Color.green;
    public Color warningColor = Color.yellow;
    public Color overloadColor = Color.red;

    void Update()
    {
        if (PowerManager.Instance == null) return;

        int used = PowerManager.Instance.usedPower;
        int total = PowerManager.Instance.totalPower;

        // Prevent divide / slider issues
        if (total < 1)
            total = 1;

        // Update bar values
        powerBar.maxValue = total;
        powerBar.value = used;

        // Update text
        powerText.text = used + " / " + total;

        // Update bar color
        if (used > total)
        {
            fillImage.color = overloadColor;
        }
        else if (used >= total * 0.8f)
        {
            fillImage.color = warningColor;
        }
        else
        {
            fillImage.color = normalColor;
        }
    }
}