using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TheEnd : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        EventManager.StartListening("PointTaken", ActiveEndScene);
    }

    private void ActiveEndScene(object obj)
    {
        int i = (int)obj;
        if (i == 6)
        {
            transform.GetChild(0).gameObject.SetActive(true);
        }
    }
}
