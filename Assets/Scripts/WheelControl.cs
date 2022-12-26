using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelControl : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;
    private float _speed = 200;
    // Start is called before the first frame update
    void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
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
    }
}
