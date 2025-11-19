using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonHandler : MonoBehaviour
{
    // Allows a string to be typed in here.
    [SerializeField] string sceneToLoad;
    public void StartButton()
    {
        // Sets the global score to 0
        PlayerPrefs.SetInt("Score", 0);
        // Unfreezes time
        Time.timeScale = 1;
        // Loads a scene
        SceneManager.LoadScene(sceneToLoad);
    }

    public void RestartButton()
    {
        Time.timeScale = 1;
        // Reloads scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitButton()
    {
        // Quits
        Application.Quit();
    }
}
