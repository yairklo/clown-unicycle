using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WheelControl : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;
    private Transform _transform;
    private float _speed = 3000;
    private float _jumpForce = 10;
    private bool _jumpMode;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _transform = GetComponent<Transform>();

    }

    // Update is called once per frame
    void Update()
    {
        //TODO ground
        if (Input.GetKeyDown(KeyCode.UpArrow) & !_jumpMode)
        {
            _rigidbody2D.velocity += Vector2.up * _jumpForce;
        }

        if (Input.GetKey(KeyCode.RightArrow) & !_jumpMode)
        {
            _rigidbody2D.AddForce(Vector2.right * _speed);
        }

        if (Input.GetKey(KeyCode.LeftArrow) & !_jumpMode)
        {
            _rigidbody2D.AddForce(Vector2.left * _speed);           
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            _jumpMode = true;
        }
    }
    
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            _jumpMode = false;
        }
    }
}
