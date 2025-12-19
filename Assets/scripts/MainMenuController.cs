using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject settingsPanel;

    //For when user plays game
    public void PlayGame()
    {
        SceneManager.LoadScene("Scenes/opGame"); // Loading the scene with folder path
    }

    // For When user quits game
    public void QuitGame()
    {
        Debug.Log("Quit Game");  // Logging to console

    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Stops play mode in the editor
    #else
            Application.Quit(); // Quits the game in the built version
    #endif
    }

    // For when user opens the settings
    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }
    
    // For when user opens the menu
    public void MainMenu()
    {
        SceneManager.LoadScene("Scenes/mainMenu");
    }
}
