using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    // Initialises varibale animator with type animator
    Animator animator;
    // Allows a gameobject to be dragged in here
    [SerializeField] GameObject menu;
    [SerializeField] GameObject gameOver;
    [SerializeField] GameObject cam;
    [SerializeField] GameObject UICam;
    [SerializeField] GameObject UI;
    [SerializeField] AudioClip munch;
    [SerializeField] AudioClip ouch;
    [SerializeField] AudioClip killed;
    // Sets the variable with type PlayerMovement to null / nothing.
    PlayerMovement playerMovement = null;
    AudioSource music = null;

    // Start is called before the first frame update
    void Start()
    {
        // Gets the Animator component and set that to animator.
        animator = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
        music = UICam.GetComponent<AudioSource>();
    }

    // Runs this if a trigger collision has been entered
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // If the tag of the item that got collided with is Killing, do this.
        if (collision.tag == "Killing")
        {
            // Plays the Hurt animation
            animator.SetTrigger("Hurt");
            // Stops the music
            music.Stop();
            // Plays the "killed" sound effect
            SoundManager.instance.PlayClip(killed);
            // Turns on the post processing layer
            cam.GetComponent<PostProcessLayer>().enabled = !cam.GetComponent<PostProcessLayer>().enabled;
            // Freezes the time
            Time.timeScale = 0;
            // Turns on the gameover screen
            menu.SetActive(true);
        }

        if (collision.tag == "Hurting")
        {
            // Removes the gameobject collided with
            Destroy(collision.gameObject);
            SoundManager.instance.PlayClip(ouch);
            animator.SetTrigger("Hurt");
            // Gets an array of children in the ui game object
            Transform[] allChildren = UI.GetComponentsInChildren<Transform>();
            // If the length of the array is 3, do this.
            if (allChildren.Length == 3)
            {
                // Sets the heart image to inactive
                allChildren[2].gameObject.SetActive(false);
                music.Stop();
                SoundManager.instance.PlayClip(killed);
                cam.GetComponent<PostProcessLayer>().enabled = !cam.GetComponent<PostProcessLayer>().enabled;
                Time.timeScale = 0;
                menu.SetActive(true);
            }
            else
            {
                allChildren[2].gameObject.SetActive(false);
            }
        }

        if (collision.tag == "JumpPower")
        {
            Destroy(collision.gameObject);
            SoundManager.instance.PlayClip(munch);
            if (playerMovement.jumpForce < 7)
            {
                // Multiplies the jumpforce of the player by 2
                playerMovement.jumpForce *= 2;
                // Waits for 5 seconds then runs CoolDown
                Invoke("CoolDown", 5);
            }
        }

        if (collision.tag == "Pickup")
        {
            SoundManager.instance.PlayClip(munch);
            Destroy(collision.gameObject);
            // Adds 1 to the score
            ScoreManager.instance.AddScore(1);
        }

        if (collision.tag == "Winning")
        {
            // Remembers the current score for the next level with setint, setting it to whatever Scoremanager.GetScore returns
            PlayerPrefs.SetInt("Score", ScoreManager.instance.GetScore());
            if (SceneManager.GetActiveScene().name == "Tutorial")
            {
                // Loads a scene
                SceneManager.LoadScene("Level01");
            }
            else if (SceneManager.GetActiveScene().name == "Level01")
            {
                SceneManager.LoadScene("Level02");
            }
            else if (SceneManager.GetActiveScene().name == "Level02")
            {
                SceneManager.LoadScene("Level03");
            }
            else
            {
                SceneManager.LoadScene("MainMenu");
            }
        }

        if (collision.gameObject.tag == "Launchpads")
        {
            // Adds 3 to the player jumpforce
            playerMovement.jumpForce += 3;
        }
    }

    // If you leave a trigger, this runs.
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Launchpads")
        {
            // Removes 3 from the player jumpforce
            playerMovement.jumpForce -= 3;
        }
    }
    public void CoolDown()
    {
        // Halves the player jump force
        playerMovement.jumpForce /= 2;
    }
}
