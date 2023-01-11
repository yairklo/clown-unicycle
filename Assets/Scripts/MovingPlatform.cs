using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    // Start is called before the first frame update
    public float speed; // speed of the platform
    public int indexOfStartPoint; // starting index (position of platform)
    public Transform[] points; // An array of transform points (positions where the platform needs to be).
    private int i; // index of the array.
    
    void Start()
    {
        transform.position = points[indexOfStartPoint].position; // Setting the position of the platform to
        // the position of one of the points using index "startingPoint".
    }

    // Update is called once per frame
    void Update()
    {
        //checking the distance of the platform and the point
        if (Vector2.Distance(transform.position, points[i].position) < 0.02f)
        {
            i++; // increase the index.
            if (i == points.Length)// check if the platform was on the last point after the index increase.
            {
                i = 0; // reset the index;
                transform.position = points[indexOfStartPoint].position;// move back to position of first point.
            }
        }
        
        //moving the platform to the point position with the index "i".
        transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);
    }

}
