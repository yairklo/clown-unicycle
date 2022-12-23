using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowWheelPosition : MonoBehaviour
{
    public Transform wheel;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = wheel.position;
    }
}
