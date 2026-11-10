using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LaughMeter : MonoBehaviour
{
    public float Meter = 100f;
    public float maxMeter = 100f;   // refills can't go above this

    [Header("Display")]
    [Tooltip("A UI Image with Image Type = Filled (Horizontal). It shows how full the meter is.")]
    public Image fillImage;
    [Tooltip("The number text. If this script is on the text object, it is found automatically.")]
    public TextMeshProUGUI uiText;
    [Tooltip("Untick to hide the number and show only the bar.")]
    public bool showNumber = true;

    private float holdTime = 0f;    // seconds spacebar has been held this press

    void Start()
    {
        if (uiText == null) uiText = GetComponent<TextMeshProUGUI>();
        UpdateDisplay();
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.GameOver) return;

        if (PlayerInput.LaughHeld)
        {
            // Meter pauses while laughing; remember how long
            holdTime += Time.deltaTime;
        }
        else
        {
            // On release, add the held seconds back
            if (holdTime > 0f)
            {
                Meter = Mathf.Min(Meter + holdTime, maxMeter);
                holdTime = 0f;
            }

            Meter -= Time.deltaTime;
        }

        if (Meter <= 0f)
        {
            Meter = 0f;
            if (GameManager.Instance != null) GameManager.Instance.Win();
        }

        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (fillImage != null)
            fillImage.fillAmount = Mathf.Clamp01(Meter / maxMeter);

        if (uiText != null)
        {
            uiText.enabled = showNumber;
            if (showNumber) uiText.text = Mathf.CeilToInt(Meter).ToString();
        }
    }
}
