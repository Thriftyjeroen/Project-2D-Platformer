using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

public class AnimationHandler : MonoBehaviour
{
    Rigidbody2D rb = null; // Sets the variable with type RigidBody2D to null / nothing.
    private Animator animator; // Initialises variable animator with type Animator.
    private SpriteRenderer spriteRenderer;
    private ParticleSystem speedParticles;
    private ParticleSystem.ShapeModule shape;
    public AudioClip speedUpSound;

    // Start is called before the first frame update
    void Start()
    {
        // Gets the Rigidbody2D component and set that to rb.
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        speedParticles = GetComponent<ParticleSystem>();
        shape = speedParticles.shape;
    }

    // Update is called once per frame
    void Update()
    {
        // If the rigidbody x velocity is more than 1, do this
        if (rb.linearVelocity.x > 1f)
        {
            // Does not set the playerspriter to flip
            spriteRenderer.flipX = false;
            // Flips the particle direction
            shape.rotation = new Vector3(0, -90, 0);
        }
        // If the rigidbody x velocity is less than -1, do this
        else if (rb.linearVelocity.x < -1f)
        {
            // Sets the playerspriter to flip
            spriteRenderer.flipX = true;
            shape.rotation = new Vector3(180, -90, 0);
        }

        // the rigidbody y velocity is higher than 3 and the player is not jumping
        if (rb.linearVelocity.y > 3 && animator.GetBool("Jumping") == false)
        {
            // Sets jumping animation bool thingy to true
            animator.SetBool("Jumping", true);
        }

        if (rb.linearVelocity.magnitude > 1)
        {
            animator.SetBool("Walking", true);
        }
        else
        {
            animator.SetBool("Walking", false);
        }

        // If the absolute value of the rigidbody x velocity is higher than 5.5, do this
        if (Mathf.Abs(rb.linearVelocity.x) > 5.5f)
        {
            animator.SetBool("Running", true);
            // If the speed particles are not playing, do this.
            if (!speedParticles.isPlaying)
            {
                // Plays the sound indicating you have reached terminal velocity
                SoundManager.instance.PlayClip(speedUpSound);
                // Starts the speedparticles
                speedParticles.Play();
            }
        }
        // Else
        else
        {
            animator.SetBool("Running", false);
            if (speedParticles.isPlaying)
            {
                // Stops the speed particles
                speedParticles.Stop();
            }
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Level")
        {
            animator.SetBool("Jumping", false);
        }
    }
}
