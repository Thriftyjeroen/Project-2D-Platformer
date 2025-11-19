using System.Collections;
using System.Collections.Generic;
// Imports the neccesary thingies to use TextMeshPro
using TMPro;
// Imports the Unity Engine thingies to use this script with unity
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    // Initialises the text
    [SerializeField] TMP_Text text;
    // Allows other scripts to call functions from ScoreManager.
    public static ScoreManager instance = null;				

    void Awake()
    {
        AddScore(PlayerPrefs.GetInt("Score"));
        // Check if there is already an instance of ScoreManager
        if (instance == null)
            // If not, set it to this.
            instance = this;
        // If instance already exists:
        else if (instance != this)
            // Destroy this, this enforces our singleton pattern so there can only be one instance of ScoreManager.
            Destroy(gameObject);
    }

    public void AddScore(int pScore)
    {
        // Gets the score that is displayed now
        int oldScore = int.Parse(text.text.Split(" ")[1]);
        // Adds the score amount that is needed to the score
        text.text = $"Score: {oldScore + pScore}";
    }

    public int GetScore()
    {
        // Gets the current score
        return int.Parse(text.text.Split(" ")[1]);
    }
}
