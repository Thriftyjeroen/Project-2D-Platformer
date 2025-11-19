using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

public class AutoScroll : MonoBehaviour
{
    // Makes a new list
    public List<GameObject> waypoints = new List<GameObject>();
    // Makes a new float
    public float speed = 2f;
    public int index = 0;
    // Update is called once per frame
    void Update()
    {       // The code here moves a GameObject through a series of waypoints, also, a modified version of a tutorial Jorick recommended
            Vector2 destination = new Vector2(waypoints[index].transform.position.x, waypoints[index].transform.position.y + 4);
            Vector2 newPos = Vector2.MoveTowards(transform.position, destination, speed * Time.deltaTime);
            transform.position = newPos;
            float distance = Vector2.Distance(transform.position, destination);
            // Checks if the index needs to be incremented
            if (distance <= 0.05 && index < waypoints.Count - 1)
            {
                // Adds 1 to index
                index++;
            }
    }
}