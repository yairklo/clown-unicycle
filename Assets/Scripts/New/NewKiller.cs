using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Unity.VisualScripting;
using UnityEngine;

public class NewKiller : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;

    [SerializeField] private float deathDelay;
    [SerializeField] private bool withoutDeath;
    [SerializeField] private GameObject gameOverCanvas;
    [SerializeField] private int lifeInBeginning;
    [SerializeField] private bool withoutLife;
    private int life;
    
    private bool isDead = false;
    private bool isFrozen = false;
    private Vector3 startPosition;

    private Vector3 _checkPoint = Vector3.zero;
    //[SerializeField] private NewKiller _killer;
    [SerializeField] private CapsuleCollider2D _capsuleCollider2D;
    
    
    private bool _killMe; //false by default
    [SerializeField] private NewStabilizers _stabilizers;
    [SerializeField] private float deathAngle;

    private void Start()
    {
        life = lifeInBeginning;
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _checkPoint = transform.parent.position;
        startPosition = _checkPoint;
        _stabilizers.Initialize(CheckDeath);
        _capsuleCollider2D = transform.GetComponent<CapsuleCollider2D>();
        EventManager.TriggerEvent("Reset", life);
        DoFreeze();
        isDead = false;
        InvokeRepeating(nameof(GetFps), 1, 1);
    }

    private void RestartGame()
    {
        //EventManager.TriggerEvent("Restart", null);
        life = lifeInBeginning;
        transform.parent.position = startPosition;
        _checkPoint = startPosition;
        DoFreeze();
        isDead = false;
        transform.localPosition = Vector3.zero;
        transform.rotation = Quaternion.identity;
        EventManager.TriggerEvent("Reset", life);
        _killMe = false;
    }
    
    void GetFps()
    {
        //Debug.Log("Fps: " + (int) (1f/Time.unscaledDeltaTime));
    }


    public void ResetPlayer()
    {
        //_capsuleCollider2D.enabled = false;
        transform.parent.position = _checkPoint;
        transform.localPosition = Vector3.zero;
        transform.rotation = Quaternion.identity;
        EventManager.TriggerEvent("Reset", life);
        
        _killMe = false;
        DoFreeze();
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

    public void UndoKillMe()
    {
        _killMe = false;
    }


    
    
    void OnEnable ()
    {
        EventManager.StartListening("CheckPoint", (x)=> _checkPoint = (Vector3)x);
        EventManager.StartListening("LifeTaken", (x)=> life = (life + (int)x) > lifeInBeginning ?
                                                                            lifeInBeginning : (life + (int)x));
        EventManager.StartListening("Freeze", (x)=>DoFreeze());
        EventManager.StartListening("UnFreeze", (x)=>UnFreeze());
        
        EventManager.StartListening("Restart", (x)=>RestartGame());
    }
    
    // Update is called once per frame
    void Update()
    {
        if (!isDead & (VirtualKeys.GetKeyDown(KeyCode.A) | VirtualKeys.GetKeyDown(KeyCode.D) |
            VirtualKeys.GetKeyDown(KeyCode.LeftArrow) | VirtualKeys.GetKeyDown(KeyCode.W) |
            VirtualKeys.GetKeyDown(KeyCode.RightArrow)))
        {
            if (isFrozen)
            { 
                isFrozen = false; 
                _rigidbody2D.constraints = RigidbodyConstraints2D.None; 
                EventManager.TriggerEvent("UnFreeze", _checkPoint);
            }
        }
        if (_killMe & !withoutDeath & !isDead)
        {
            isDead = true;
            DoFreeze();
            StartCoroutine(kill());
            EventManager.TriggerEvent("Death", null);

        }
    }

    private IEnumerator kill()
    {
        yield return new WaitForSeconds(deathDelay);
        if (withoutLife)
        {
            ResetPlayer();
        }
        else
        {
            life -= 1;
            if (life <= 0)
            {
                RestartGame();
            }
            else
            {
                ResetPlayer();
            }
        }
    }

    private void DoFreeze()
    {
        if (isFrozen)
            return;
        isFrozen = true;
        _rigidbody2D.constraints = RigidbodyConstraints2D.FreezeAll;
        EventManager.TriggerEvent("Freeze", _checkPoint);
    }

    private void UnFreeze()
    {
        if (!isFrozen)
            return;
        isFrozen = false;
        _rigidbody2D.constraints = RigidbodyConstraints2D.None;
    }

    public void SetWithoutDeath(bool withDeath)
    {
        withoutDeath = withDeath;
    }
}