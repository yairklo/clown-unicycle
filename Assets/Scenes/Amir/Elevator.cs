using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Elevator : MonoBehaviour
{
    private float _height = 5.5f;
    private Vector2 _pentHouse;
    private Vector2 _target;
    private float _speed = 0.02f;
    private bool _isElevatorDown;
    private Vector2 _position;
    private Rigidbody2D _rigidbody2D;
    

    
    // Start is called before the first frame update
    void Start()
    {
        _position = transform.position;
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _pentHouse = new Vector2(_position.x, _position.y + _height);
        _target = _position;
    }

    // Update is called once per frame
    void Update()
    {
    }

    void StartElevator()
    {
        _position = Vector2.Lerp(_position, _target, _speed);
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("wheel") && _target != _pentHouse)
        {
            _target = _pentHouse;
        }
    }


    private void FixedUpdate()
    {
        _position = Vector2.Lerp(_position, _target, _speed);
        _rigidbody2D.MovePosition(_position);
    }
}


























