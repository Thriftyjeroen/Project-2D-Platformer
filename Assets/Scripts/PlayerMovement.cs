using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    // Sets the variable with type PlayerMovement to null / nothing.
    Rigidbody2D rb = null;
    float horizontalInput = 0;

    // Allows a gameobject to be dragged in here for GameObject menu.
    [SerializeField] AudioClip jumpSound;
    [SerializeField] float speed = 5f;
    public float jumpForce = 6.5f;

    // Sets the canJump bool to false
    bool canJump = false;

    // Runs on start 
    void Start()
    {
        // Gets the Rigidbody2D component and set that to rb.
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // Sets horizontalInput to the horizontal axis times the speed
        horizontalInput = Input.GetAxis("Horizontal") * speed;

        // If shift is held, do this
        if (Input.GetKey(KeyCode.LeftShift))
        {
            // Does the same as the horizontalInput above but 1.5 times more
            horizontalInput = Input.GetAxis("Horizontal") * speed * 1.5f;
        }

        // Sets the current velocity to (x= horizontalInput, y= y)
        rb.linearVelocity = new Vector2(horizontalInput, rb.linearVelocity.y);

        // If space, w or up arrow is pressed, and you can jump, do this
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && canJump)
        {
            // Plays jumpSound via Soundmanager
            SoundManager.instance.PlayClip(jumpSound);
            // Adds force to the rigidbody, "launching it up"
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    // Runs this if a trigger collision has been entered
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Level")
        {
            canJump = true;
        }
    }

    // If you leave a trigger, this runs.
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Level")
        {
            // Sets bool canJump to false
            canJump = false;
        }
    }
}
