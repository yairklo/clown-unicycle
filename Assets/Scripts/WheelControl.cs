using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelControl : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;
    private Transform _transform;
    private float _speed = 300;
    private float _jumpForce = 80000;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _transform = GetComponent<Transform>();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.RightArrow))
        {
            _rigidbody2D.AddForce(Vector2.right * _speed);
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            _rigidbody2D.AddForce(Vector2.left * _speed);           
        }
        
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            _rigidbody2D.AddForce(Vector2.up * _jumpForce);           
        }
    }
}
