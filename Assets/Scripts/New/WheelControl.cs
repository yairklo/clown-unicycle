using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class WheelControl : MonoBehaviour
{
    [SerializeField] private float jumpSpeed = 20f;
    [SerializeField] private SpriteRenderer clownSprite;
    [SerializeField] private SpriteRenderer seatSprite;
    [SerializeField] private Rigidbody2D basket;
    private Transform _basketTransform;
    public ClownControl clownControl;
    public GameObject clownKiller;
    [SerializeField] private float _speed = 10;

    [SerializeField] private float speedForAnimation;
    //[SerializeField] private float _jumpSpeed = 100;
    private bool _jumpMode;
    private float _forceDirection = 1;
    private Rigidbody2D _rigidbody2D;
    //private FaceDirection _direction = FaceDirection.Right;
    private bool isFrozen = false;
    private Vector3 startPosition;
    private Vector3 _checkPoint;
    private float _jumpThreshold = 0.2f;
    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _basketTransform = basket.GetComponent<Transform>();
        startPosition = new Vector3(0.441942215f, 0.525164127f, 0);
        _checkPoint = Vector3.zero;
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log("_jumpMode = " + _jumpMode);
        speedForAnimation = _rigidbody2D.velocity.x;
        if (isFrozen)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.W) & !_jumpMode)
        {
            if (Mathf.Abs(_rigidbody2D.velocity.x) <= _jumpThreshold)
            {
                var basketDirection = Mathf.Deg2Rad * _basketTransform.rotation.eulerAngles.z + Mathf.PI / 2;
                var vec = Vector2.up * Mathf.Sin(basketDirection) + Vector2.right * Mathf.Cos(basketDirection);
                _rigidbody2D.velocity += jumpSpeed * vec;
            }
            else
            {
                _rigidbody2D.velocity += jumpSpeed * Vector2.up + Vector2.right * _rigidbody2D.velocity.x;
                basket.velocity += jumpSpeed * Vector2.up + Vector2.right * _rigidbody2D.velocity.x;
            }
            
            //_rigidbody2D.velocity += Vector2.up * _jumpSpeed;
            //basket.velocity += Vector2.up * (3 * _jumpSpeed);
        }

        if (Input.GetKey(KeyCode.D) & !_jumpMode & !Input.GetKey(KeyCode.A))
        {
            _forceDirection = 1;
            /*if (_direction != FaceDirection.Right & !clownControl.ClownInJump())
            {
                FlipClownAndSeat();
                _direction = FaceDirection.Right;
                var clownKillerRotation = clownKiller.transform.localScale;
                clownKiller.transform.localScale = new Vector3(-clownKillerRotation.x, clownKillerRotation.y, clownKillerRotation.z);
            }*/
        }

        if (Input.GetKey(KeyCode.A) & !_jumpMode & !Input.GetKey(KeyCode.D))
        {
            _forceDirection = -1;
            /*if (_direction != FaceDirection.Left  & !clownControl.ClownInJump())
            {
                FlipClownAndSeat();
                _direction = FaceDirection.Left;
                var clownKillerRotation = clownKiller.transform.localScale;
                clownKiller.transform.localScale = new Vector3(-clownKillerRotation.x, clownKillerRotation.y, clownKillerRotation.z);
            }*/
        }
    }

    private void FixedUpdate()
    {
        _rigidbody2D.AddForce(Vector2.right * (_speed * _forceDirection));
        _forceDirection = 0;
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground") 
            || other.gameObject.CompareTag("Jumpable Only")
            || other.gameObject.CompareTag("Jumpable & Deadly")
            || other.gameObject.CompareTag("Jumpable & Undeadly"))
        {
            //Debug.Log("Exit");

            _jumpMode = true;
        }
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.enabled & (other.gameObject.CompareTag("Ground") 
            || other.gameObject.CompareTag("Jumpable Only")
            || other.gameObject.CompareTag("Jumpable & Deadly")
            || other.gameObject.CompareTag("Jumpable & Undeadly")))
        {
            //Debug.Log("Stay");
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
    
    void OnEnable ()
    {
        EventManager.StartListening ("Freeze", Freeze);
        EventManager.StartListening ("UnFreeze", UnFreeze);
        EventManager.StartListening ("Reset", Reset);

    }

    void Freeze(object obj)
    {
        _rigidbody2D.constraints = RigidbodyConstraints2D.FreezeAll;
        isFrozen = true;
        _checkPoint = (Vector3)obj;
    }


    void UnFreeze(object obj)
    {
        _rigidbody2D.constraints = RigidbodyConstraints2D.None;
        isFrozen = false;
    }

    private void Reset(object obj)
    {
        transform.position = startPosition + _checkPoint;
        transform.rotation = Quaternion.identity;
    }
}
