using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // 🔹 Add this line to link the UI settings panel
    public GameObject settingsPanel;

    public void PlayGame()
    {
        SceneManager.LoadScene("Scenes/opGame"); // Load the scene with folder path
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");  // Logs to console

    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Stops play mode in the editor
    #else
            Application.Quit(); // Quits the game in a built version
    #endif
    }


    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("Scenes/mainMenu");
    }
}
