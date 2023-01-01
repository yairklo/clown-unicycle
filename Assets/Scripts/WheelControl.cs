using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WheelControl : MonoBehaviour
{
    [SerializeField] private bool flipClown;
    [SerializeField] private Transform Players;
    [SerializeField] private float _speedAtJump;
    
    private Rigidbody2D _rigidbody2D;
    [SerializeField] private Rigidbody2D _basket;
    private float _speed = 100;
    private float _jumpSpeed = 10;
    private bool _jumpMode;
    private float _forceDirection = 1;
    private bool _isTurnRight = true;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) & !_jumpMode)
        {
            _rigidbody2D.velocity *= _speedAtJump;
            _rigidbody2D.velocity += Vector2.up * _jumpSpeed;
            _basket.velocity += Vector2.up * (3 * _jumpSpeed);
        }

        if (Input.GetKey(KeyCode.RightArrow) & !_jumpMode & !Input.GetKey(KeyCode.LeftArrow))
        {
            _forceDirection = 1;
            if (flipClown && !_isTurnRight)
            {
                //Players.RotateAround(transform.position, transform.up, 180);
                _isTurnRight = true;
            }

        }

        if (Input.GetKey(KeyCode.LeftArrow) & !_jumpMode & !Input.GetKey(KeyCode.RightArrow))
        {
            _forceDirection = -1;
            if (flipClown && _isTurnRight)
            {
                //Players.RotateAround(transform.position, transform.up, 180);
                _isTurnRight = false;
            }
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
