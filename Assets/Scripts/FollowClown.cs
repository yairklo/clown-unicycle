using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowClown : MonoBehaviour
{
    private Transform clown;

    private Vector3 startPosition;
    // Start is called before the first frame update
    void Start()
    {
        startPosition = new Vector3(0, transform.position.y, transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = clown.position.x * Vector3.right + startPosition;
    }
    
    void OnEnable ()
    {
        EventManager.StartListening ("Reset", SetClown);
    }

    void SetClown(object obj)
    {
        clown = (Transform)obj;
    }

}
