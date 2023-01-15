using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectable : MonoBehaviour
{
    [SerializeField] private int id;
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
        EventManager.StartListening("Restart", (x)=> gameObject.SetActive(true));
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("ClownCatalyst") || col.CompareTag("wheel"))
        {
            EventManager.TriggerEvent("PointTaken", id);
            gameObject.SetActive(false);
            //Destroy(gameObject);
        }
    }
    
}
