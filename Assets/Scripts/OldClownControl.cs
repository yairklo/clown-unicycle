using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class OldClownControl : MonoBehaviour
{
    private float _jumpForce = 600;
    private SpringJoint2D _springJoint2D;
    private Rigidbody2D _rigidbody2D;
    private Transform _transform;
    private bool _jumpMode;
    public GameObject wheel;
    public GameObject basket;
    public GameObject stabilizer;
    public Collider2D clownCatcher;
    // Start is called before the first frame update
    void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _springJoint2D = GetComponent<SpringJoint2D>();
        _transform = GetComponent<Transform>();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) & !_jumpMode)
        {
            Jump();
        }
    }
    
    private void Jump()
    {
        _jumpMode = true;
        basket.SetActive(false);
        stabilizer.SetActive(false);
        _springJoint2D.enabled = false;
        _rigidbody2D.AddForce(_transform.up * _jumpForce);
        clownCatcher.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("ClownCatcher") & _jumpMode)
        {
            Debug.Log("hi");
            _jumpMode = false;
            var wheelPosition = wheel.transform.position;
            basket.SetActive(true);
            basket.GetComponent<HingeJoint2D>().enabled = false;
            basket.transform.position = wheelPosition + Vector3.up * (1 / 2f + 0.56f); // TODO wheel size?? 
            ZeroRotation(basket);
            basket.GetComponent<HingeJoint2D>().enabled = true;
            stabilizer.SetActive(true);
            ZeroRotation(gameObject);
            _transform.position = wheelPosition + Vector3.up * 1.6f; //  TODO 1.6???
            _springJoint2D.enabled = true;
            clownCatcher.enabled = false;
        }
    }

    private static void ZeroRotation(GameObject go)
    {
        go.transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    public bool ClownInJump()
    {
        return _jumpMode;
    }
    
    
    // TODO change catalyst direction, and collision with ground
}
