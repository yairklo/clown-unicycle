using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class WheelControl : MonoBehaviour
{
    [SerializeField] private float horizontalJumpSpeed = 1.7f;
    [SerializeField] private SpriteRenderer clownSprite;
    [SerializeField] private SpriteRenderer seatSprite;
    [SerializeField] private Rigidbody2D basket;
    
    public ClownControl clownControl;
    public GameObject clownKiller;
    [SerializeField] private float _speed = 100;
    [SerializeField] private float _jumpSpeed = 10;
    private bool _jumpMode;
    private float _forceDirection = 1;
    private Rigidbody2D _rigidbody2D;
    private FaceDirection _direction = FaceDirection.Right;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) & !_jumpMode)
        {
            _rigidbody2D.velocity *= horizontalJumpSpeed;
            _rigidbody2D.velocity += Vector2.up * _jumpSpeed;
            basket.velocity += Vector2.up * (3 * _jumpSpeed);
        }

        if (Input.GetKey(KeyCode.RightArrow) & !_jumpMode & !Input.GetKey(KeyCode.LeftArrow))
        {
            _forceDirection = 1;
            if (_direction != FaceDirection.Right & !clownControl.ClownInJump())
            {
                FlipClownAndSeat();
                _direction = FaceDirection.Right;
                var clownKillerRotation = clownKiller.transform.localScale;
                clownKiller.transform.localScale = new Vector3(-clownKillerRotation.x, clownKillerRotation.y, clownKillerRotation.z);
            }
        }

        if (Input.GetKey(KeyCode.LeftArrow) & !_jumpMode & !Input.GetKey(KeyCode.RightArrow))
        {
            _forceDirection = -1;
            if (_direction != FaceDirection.Left  & !clownControl.ClownInJump())
            {
                FlipClownAndSeat();
                _direction = FaceDirection.Left;
                var clownKillerRotation = clownKiller.transform.localScale;
                clownKiller.transform.localScale = new Vector3(-clownKillerRotation.x, clownKillerRotation.y, clownKillerRotation.z);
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

    private void FlipClownAndSeat()
    {
        clownSprite.flipX = !clownSprite.flipX;
        seatSprite.flipX = !seatSprite.flipX;
    }

    private enum FaceDirection
    {
        Right,
        Left
    }


}
