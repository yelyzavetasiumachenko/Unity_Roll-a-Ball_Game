using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainPanel;
    public GameObject levelsPanel;
    public GameObject settingsPanel;

    public static bool openLevelsMenu = false;

    void Start()
    {
        if (openLevelsMenu == true)
        {
            ShowLevelsMenu();
            openLevelsMenu = false;
        }
        else
        {
            ShowMainMenu(); 
        }
    }

    public void ShowMainMenu()
    {
        mainPanel.SetActive(true);
        levelsPanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    public void ShowLevelsMenu()
    {
        mainPanel.SetActive(false);
        levelsPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    public void ShowSettingsMenu()
    {
        mainPanel.SetActive(false);
        levelsPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void LoadLevel(string levelName)
    {
        SceneManager.LoadScene(levelName);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}