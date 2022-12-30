using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WheelControl : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;
    [SerializeField] private Rigidbody2D _basket;
    private float _speed = 100;
    private float _jumpSpeed = 10;
    private bool _jumpMode;
    private float _forceDirection = 1;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) & !_jumpMode)
        {
            _rigidbody2D.velocity += Vector2.up * _jumpSpeed + 0.5f * _rigidbody2D.velocity;
            _basket.velocity += Vector2.up * _jumpSpeed + 0.5f * _rigidbody2D.velocity;
        }

        if (Input.GetKey(KeyCode.RightArrow) & !_jumpMode & !Input.GetKey(KeyCode.LeftArrow))
        {
            _forceDirection = 1;
        }

        if (Input.GetKey(KeyCode.LeftArrow) & !_jumpMode & !Input.GetKey(KeyCode.RightArrow))
        {
            _forceDirection = -1;
        }
    }

    private void FixedUpdate()
    {
        _rigidbody2D.AddForce(Vector2.right * (_speed * _forceDirection));
        _forceDirection = 0;
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            _jumpMode = true;
        }
    }
    
    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            _jumpMode = false;
        }
    }
    
    
}
