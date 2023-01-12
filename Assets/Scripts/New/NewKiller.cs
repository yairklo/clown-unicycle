using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NewKiller : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;

    [SerializeField] private float deathDelay;
    [SerializeField] private bool withoutDeath;
    [SerializeField] private GameObject gameOverCanvas;
    private bool isDead = false;
    private bool isFrozen = false;

    private Vector3 _checkPoint = Vector3.zero;
    //[SerializeField] private NewKiller _killer;
    [SerializeField] private CapsuleCollider2D _capsuleCollider2D;
    
    
    private bool _killMe; //false by default
    [SerializeField] private NewStabilizers _stabilizers;
    [SerializeField] private float deathAngle;

    private void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _checkPoint = transform.parent.position;
        _stabilizers.Initialize(CheckDeath);
        _capsuleCollider2D = transform.GetComponent<CapsuleCollider2D>();
        EventManager.TriggerEvent("Reset", null);
        if (!isFrozen)
        {
            DoFreeze();
        }
        isDead = false;
        InvokeRepeating(nameof(GetFps), 1, 1);
    }
    
    void GetFps()
    {
        //Debug.Log("Fps: " + (int) (1f/Time.unscaledDeltaTime));
    }


    private void ResetPlayer()
    {
        //_capsuleCollider2D.enabled = false;
        transform.parent.position = _checkPoint;
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
        EventManager.TriggerEvent("Reset", null);
        
        _killMe = false;
        if (!isFrozen)
        {
            DoFreeze();
        }
        isDead = false;
    }

    public bool IsDead()
    {
        return isDead;
    }


    private void CheckDeath(float angle)
    {
        /*Debug.Log(angle);
        if (angle > deathAngle)
            _killMe = true;*/
    }
    
    
    private void OnCollisionEnter2D(Collision2D col)
    {
        //Debug.Log(col.gameObject.tag);
        if (col.enabled & (col.gameObject.CompareTag("Ground")
            || col.gameObject.CompareTag("Jumpable & Deadly")
            || col.gameObject.CompareTag("Deadly Only")))
        {
            _killMe = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Ground")
            || col.gameObject.CompareTag("Jumpable & Deadly")
            || col.gameObject.CompareTag("Deadly Only"))
        {
            _killMe = true;
        }  
    }


    
    
    void OnEnable ()
    {
        EventManager.StartListening("CheckPoint", (x)=> _checkPoint = (Vector3)x);
    }
    
    // Update is called once per frame
    void Update()
    {
        if (!isDead & Input.anyKeyDown)//(Input.GetKeyDown(KeyCode.A) | Input.GetKeyDown(KeyCode.D) |
            //Input.GetKeyDown(KeyCode.LeftArrow) | Input.GetKeyDown(KeyCode.W) |
            //Input.GetKeyDown(KeyCode.RightArrow)))
        {
            if (isFrozen)
            {
                isFrozen = false;
               // _capsuleCollider2D.enabled = true;
               _rigidbody2D.constraints = RigidbodyConstraints2D.None;
               EventManager.TriggerEvent("UnFreeze", _checkPoint);
            }
        }
        if (_killMe & !withoutDeath & !isDead)
        {
            isDead = true;
            if (!isFrozen)
            {
                DoFreeze();
            }
            StartCoroutine(kill());
        }
    }

    private IEnumerator kill()
    {
        yield return new WaitForSeconds(deathDelay);
        ResetPlayer();
    }

    private void DoFreeze()
    {
        isFrozen = true;
        _rigidbody2D.constraints = RigidbodyConstraints2D.FreezeAll;
        
        EventManager.TriggerEvent("Freeze", _checkPoint);
    }

}