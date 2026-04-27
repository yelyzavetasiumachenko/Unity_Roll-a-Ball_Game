using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [Header("Player Settings UI")]
    public Slider speedSlider;
    public TextMeshProUGUI speedValueText;
    public TMP_Dropdown shapeDropdown;

    [Header("Color Button Outlines")]
    public Outline redOutline;
    public Outline greenOutline;
    public Outline blueOutline;

    void Start()
    {
        float savedSpeed = PlayerPrefs.GetFloat("PlayerSpeed", 10f);

        if (speedSlider != null)
        {
            speedSlider.value = savedSpeed;
            UpdateSpeedText(savedSpeed);
        }

        int savedShapeIndex = PlayerPrefs.GetInt("PlayerShape", 0);

        if (shapeDropdown != null)
        {
            shapeDropdown.value = savedShapeIndex;
        }

        int savedColorIndex = PlayerPrefs.GetInt("PlayerColor", 2);
        UpdateButtonOutlines(savedColorIndex);
    }

    private void UpdateButtonOutlines(int selectedIndex)
    {
        if (redOutline != null) redOutline.enabled = false;
        if (greenOutline != null) greenOutline.enabled = false;
        if (blueOutline != null) blueOutline.enabled = false;

        if (selectedIndex == 0 && redOutline != null) redOutline.enabled = true;
        else if (selectedIndex == 1 && greenOutline != null) greenOutline.enabled = true;
        else if (selectedIndex == 2 && blueOutline != null) blueOutline.enabled = true;
    }

    public void SetPlayerSpeed(float newSpeed)
    {
        PlayerPrefs.SetFloat("PlayerSpeed", newSpeed);
        PlayerPrefs.Save();

        UpdateSpeedText(newSpeed);
    }

    private void UpdateSpeedText(float speed)
    {
        if (speedValueText != null)
        {
            speedValueText.text = "Speed: " + speed.ToString("0");
        }
    }

    public void SetPlayerShape(int shapeIndex)
    {
        PlayerPrefs.SetInt("PlayerShape", shapeIndex);
        PlayerPrefs.Save();
    }

    public void SetColorRed() { PlayerPrefs.SetInt("PlayerColor", 0); UpdateButtonOutlines(0); }
    public void SetColorGreen() { PlayerPrefs.SetInt("PlayerColor", 1); UpdateButtonOutlines(1); }
    public void SetColorBlue() { PlayerPrefs.SetInt("PlayerColor", 2); UpdateButtonOutlines(2); }
}
