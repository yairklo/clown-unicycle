using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelSizeSelect : MonoBehaviour
{
    public GameObject basket;
    public float size = 1;

    private void Awake()
    {
        if (size != 1)
        {
            transform.localScale = Vector3.one * size;
        }
        basket.transform.position = transform.position += Vector3.up * (size / 2 + 0.5f);
        basket.GetComponent<HingeJoint2D>().anchor = Vector2.down * (size / 2 + 0.5f);
    }

    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
