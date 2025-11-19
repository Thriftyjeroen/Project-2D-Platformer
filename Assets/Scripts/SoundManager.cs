using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioSource efxSource;                   //Drag a reference to the audio source which will play the sound effects.
    public static SoundManager instance = null;     //Allows other scripts to call functions from SoundManager.				

    void Awake()
    {
        // Check if there is already an instance of SoundManager
        if (instance == null)
            // If not, set it to this.
            instance = this;
        // If instance already exists:
        else if (instance != this)
            // Destroy this, this enforces our singleton pattern so there can only be one instance of SoundManager.
            Destroy(gameObject);
    }

    //Used to play single sound clips.
    public void PlayClip(AudioClip clip)
    {
        // Set the clip of our efxSource audio source to the clip passed in as a parameter.
        efxSource.clip = clip;

        // Play the clip.
        efxSource.Play();
    }
}
