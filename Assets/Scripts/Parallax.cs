using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parallax : MonoBehaviour
{
    private float length;                                               // The length of the sprite
    // private float height;                                               // The height of the sprite
    private float startPosition_x;                                      // The horizontal starting position of the sprite
    private float startPosition_y;                                      // The vertical starting position of the sprite
    [SerializeField] private float shift;                               // the amount of shifting done by the effect
    [SerializeField] private new GameObject camera;                     // The camera object that the parallax relates to

    // Start is called before the first frame update
    void Start()
    {
        startPosition_x = transform.position.x;                         // Save the starting horizontal position of the sprite
        startPosition_y = transform.position.y;                         // Save the starting horizontal position of the sprite
        length = GetComponent<SpriteRenderer>().bounds.size.x;          // Save the lenght of the sprite
        // height = GetComponent<SpriteRenderer>().bounds.size.y;          // Save the height of the sprite
    }

    // Update is called once per frame
    void Update()
    {
        float distance_x = camera.transform.position.x * shift;         // Determine horizontal distance the sprite should move
                                                                        // float distance_y = camera.transform.position.y * shift;         // Determine vertical distance the sprite should move
        transform.position = new Vector2(startPosition_x + distance_x, startPosition_y);       // Set the new sprite position based on the horizontal and vertical distances
        //transform.position = new Vector2(startPosition_x + distance_x, startPosition_y + distance_y);       // Set the new sprite position based on the horizontal and vertical distances
    }
}
