using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class WheelControl : MonoBehaviour
{
    [SerializeField] private float jumpSpeed = 20f;
    private float _originaljumpSpeed;
    [SerializeField] private SpriteRenderer clownSprite;
    [SerializeField] private SpriteRenderer seatSprite;
    [FormerlySerializedAs("basket")] [SerializeField] private Rigidbody2D clown;
    private Transform _basketTransform;
    public ClownControl clownControl;
    public GameObject clownKiller;
    [SerializeField] private float _speed = 10;
    [SerializeField] private float speedForAnimation;
    [SerializeField] private float _fallGravity = 1.5f;
    private float _gravityThershold = 0.1f;

    private bool _jumpMode;
    private float _forceDirection = 1;
    private Rigidbody2D _rigidbody2D;
    //private FaceDirection _direction = FaceDirection.Right;
    private bool isFrozen = false;
    private Vector3 startPosition = Vector3.zero;
    private Vector3 _checkPoint;
    private float _jumpThreshold = Mathf.PI;
    //SOUND
    [SerializeField] private AudioSource jumpSoundEffect;
    private float _horizonatlJumpActivator = 1;
    
    
    private void Awake()
    {
        _originaljumpSpeed = jumpSpeed;
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _basketTransform = clown.GetComponent<Transform>();
        startPosition = new Vector3(0.441942215f, 0.525164127f, 0);
        _basketTransform = clown.GetComponent<Transform>();
        _checkPoint = Vector3.zero;
    }

    // Update is called once per frame
    void Update()
    {
        speedForAnimation = _rigidbody2D.velocity.x;
        if (isFrozen)
        {
            return;
        }
        if (VirtualKeys.GetKeyDown(KeyCode.W) & !_jumpMode)
        {
            //SOUND
            jumpSoundEffect.Play();
            var xVelocity =  _rigidbody2D.velocity.x;
            var momentumFrac = JumpCurve(xVelocity);
            var clownAngFrac = 1 - momentumFrac;
            
            // Momentum Direction Section
            _rigidbody2D.velocity += momentumFrac * jumpSpeed * Vector2.up + _horizonatlJumpActivator * momentumFrac * xVelocity * Vector2.right;
            clown.velocity += momentumFrac * jumpSpeed * Vector2.up + _horizonatlJumpActivator * momentumFrac * xVelocity * Vector2.right;
            
            // Clown Direction section
            var clownDirection = Mathf.Deg2Rad * _basketTransform.rotation.eulerAngles.z + Mathf.PI / 2;
            var vec = Vector2.up * Mathf.Sin(clownDirection) + Vector2.right * Mathf.Cos(clownDirection);
            _rigidbody2D.velocity += jumpSpeed * clownAngFrac * vec;
            
            
            /*if (Mathf.Abs(xVelocity) <= _jumpThreshold)
            {
                
                var basketDirection = Mathf.Deg2Rad * _basketTransform.rotation.eulerAngles.z + Mathf.PI / 2;
                var vec = Vector2.up * Mathf.Sin(basketDirection) + Vector2.right * Mathf.Cos(basketDirection);
                _rigidbody2D.velocity += jumpSpeed * vec;
            }
            else
            {
                _rigidbody2D.velocity += jumpSpeed * Vector2.up + Vector2.right * _rigidbody2D.velocity.x;
                basket.velocity += jumpSpeed * Vector2.up + Vector2.right * _rigidbody2D.velocity.x;
            }*/
            
            //_rigidbody2D.velocity += Vector2.up * _jumpSpeed;
            //basket.velocity += Vector2.up * (3 * _jumpSpeed);
        }

        if (VirtualKeys.GetKey(KeyCode.D) & !_jumpMode & !VirtualKeys.GetKey(KeyCode.A))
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

        if (VirtualKeys.GetKey(KeyCode.A) & !_jumpMode & !VirtualKeys.GetKey(KeyCode.D))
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

        if (_jumpMode & Mathf.Abs(_rigidbody2D.velocity.y) <= _gravityThershold)
        {
            _rigidbody2D.gravityScale = _fallGravity;
        }
    }

    private float JumpCurve(float xVelocity)
    {
        if (Mathf.Abs(xVelocity) <= _jumpThreshold)
        {
            return (Mathf.Cos(Mathf.Abs(xVelocity) - Mathf.PI) + 1) / 2;
        }
        return 1;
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
            _jumpMode = false;
            _rigidbody2D.gravityScale = 1;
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
        if (obj != null)
            _checkPoint = (Vector3)obj;
    }


    void UnFreeze(object obj)
    {
        _rigidbody2D.constraints = RigidbodyConstraints2D.None;
        isFrozen = false;
        if (obj != null)
            _checkPoint = (Vector3)obj;
    }

    private void Reset(object obj)
    {
        transform.localPosition = Vector3.zero;
        transform.rotation = Quaternion.identity;
    }


    public void ZeroJumpSpeed()
    {
        jumpSpeed = 0;
    }
    public void ResetJumpSpeed()
    {
        jumpSpeed = _originaljumpSpeed;
    }
    
    public void ActivateHorizontalJump()
    {
        _horizonatlJumpActivator = 1;
    }
    
    public void DeactivateHorizontalJump()
    {
        _horizonatlJumpActivator = 0;
    }
}
