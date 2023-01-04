using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bird : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float distanceFromClown;
    [SerializeField] private float high;

    private bool isActive;
    // Start is called before the first frame update
    void Start()
    {
        StopActivity();
    }

    // Update is called once per frame
    void Update()
    {
        if (isActive)
        {
            transform.position += Vector3.left * (speed * Time.deltaTime);
        }   
    }

    public void CreateBird(Vector3 clownPosition)
    {
        transform.position = clownPosition + Vector3.right * distanceFromClown +
                             Vector3.up * high;
        Activate();
    }

    public void StopActivity()
    {
        isActive = false;
        gameObject.SetActive(false);
    }

    private void Activate()
    {
        isActive = true;
        gameObject.SetActive(true);

    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("ClownCatalyst"))
            Debug.Log("Bird touched the clown");
    }
}
