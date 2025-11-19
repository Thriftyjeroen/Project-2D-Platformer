using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

public class PauseMenuHandler : MonoBehaviour
{
    // Allows a gameobject to be dragged in here for GameObject menu
    [SerializeField] GameObject menu;
    [SerializeField] GameObject gameOverMenu;
    [SerializeField] GameObject cam;

    public void MenuButton()
    {
        // Freezes time
        Time.timeScale = 1;
        // Loads a scene
        SceneManager.LoadScene("MainMenu");
    }

    public void ContinueButton()
    {
        // Unfreezes time
        Time.timeScale = 1;
        // Makes the pause menu inactive
        menu.SetActive(false);
        // Toggles the post processing layer
        cam.GetComponent<PostProcessLayer>().enabled = !cam.GetComponent<PostProcessLayer>().enabled;
    }

    public void Update()
    {
        // If escape is pressed and the gameover menu is not active, do this
        if (Input.GetKeyDown(KeyCode.Escape) && !gameOverMenu.activeSelf)
        {
            cam.GetComponent<PostProcessLayer>().enabled = !cam.GetComponent<PostProcessLayer>().enabled;
            if (!menu.activeSelf)
            {
                Time.timeScale = 0;
                menu.SetActive(true);
            }
            else
            {
                Time.timeScale = 1;
                menu.SetActive(false);
            }
        }
    }
}
