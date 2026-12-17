using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    private int objectCollected = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (VirtualKeys.GetKey(KeyCode.Alpha9))
        {
            gameObject.SetActive(false);
        }
        if (objectCollected == 6)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        EventManager.StartListening("PointTaken", (x)=>objectCollected+=1);
        EventManager.StartListening("Restart", (x)=> objectCollected = 0);
    }
}
