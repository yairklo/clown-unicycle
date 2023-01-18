using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Mono.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Serialization;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class Tuturial : MonoBehaviour
{
    public GameObject canvas;
    private GameObject[] _instructions = new GameObject[9];
    private Vector3 _startPosition;
    [SerializeField] private GameObject uiPoints;

    public GameObject tutorialGround;
    public GameObject ui;
    public GameObject clown;
    private Rigidbody2D _clownRigidbody;
    private Transform _clownTransform;
    
    public GameObject wheel;
    private Rigidbody2D _wheelRigidbody;
    private Transform _wheelTransform;
    private WheelControl _wheelControl;

    private NewKiller _killer;
    private string[] _classes = new string[]
    {
        "Welcome",
        "Stabilize",
        "Move",
        "Half Full Control",
        "Vertical Jump",
        "momentum Jump",
        "Clown Direction Jump",
        "Full Control",
        "Begin",
        "Start"
    };
    
    private int  _currentClass = 0;
    
    // Start is called before the first frame update
    void Start()
    {
        //ui.SetActive(false);
        for (int i = 0; i < _instructions.Length; i++)
        {
            _instructions[i] = canvas.transform.GetChild(i).gameObject;
        }
        tutorialGround.SetActive(false);
        _killer = clown.GetComponent<NewKiller>();
        _startPosition = _killer.GetStartPosition();
        _killer.SetWithoutDeath(true);

        _wheelRigidbody = wheel.GetComponent<Rigidbody2D>();
        _wheelTransform = wheel.GetComponent<Transform>();
        _wheelControl = wheel.GetComponent<WheelControl>();
        _wheelControl.ZeroJumpSpeed();

        _clownRigidbody = clown.GetComponent<Rigidbody2D>();
        _clownTransform = clown.GetComponent<Transform>();
        
        _clownRigidbody.bodyType = RigidbodyType2D.Kinematic;
        _wheelRigidbody.bodyType = RigidbodyType2D.Kinematic;
        
        //instructions.text = _instructions[_currentInstruction];
        //StartCoroutine(FadeIn(instructions, _InstructionFadeRate));
        //readyToContinue.text = _skipToNextClass;
    }
    
    // Update is called once per frame
    void Update()
    {
        //TODO DISABLE HORIZONTAL JUMP
        
        // Skip
        if (Input.GetKeyDown(KeyCode.Space) && _classes[_currentClass] != "Welcome" && _classes[_currentClass] != "Start")
        {
            ResetTransform(_clownTransform);
            ResetTransform(_wheelTransform);
            _clownRigidbody.constraints = RigidbodyConstraints2D.None;
            _wheelRigidbody.constraints = RigidbodyConstraints2D.None;
            _clownRigidbody.bodyType = RigidbodyType2D.Kinematic;
            _wheelRigidbody.bodyType = RigidbodyType2D.Kinematic;
            _clownRigidbody.velocity = Vector2.zero;
            _wheelRigidbody.velocity = Vector2.zero;
            UpdateInstructions();
            tutorialGround.SetActive(false);
            _killer.SetWithoutDeath(true);
            _wheelControl.ResetJumpSpeed();
        }
        
        if (Input.GetKeyDown(KeyCode.Space) && _classes[_currentClass] == "Start")
        {
            _killer.SetWithoutDeath(false);
            ui.SetActive(true);
            Destroy(gameObject);
        }
        
        // Welcome
        if (Input.GetKeyDown(KeyCode.Space) && _classes[_currentClass] == "Welcome")
        {
            _wheelControl.ZeroJumpSpeed();
            UpdateInstructions();
        }
        
        // Stabilize
        if (_classes[_currentClass] == "Stabilize")
        {
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow))
            {
                _wheelControl.ZeroJumpSpeed();
                _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            }
        }
        
        // Move
        if (_classes[_currentClass] == "Move")
        {
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _clownRigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _wheelControl.ZeroJumpSpeed();
        }
        
        // Half Full Control
        if (_classes[_currentClass] == "Half Full Control")
        {
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _wheelControl.ZeroJumpSpeed();
        }
        
        // VerticalJump
        if (_classes[_currentClass] == "Vertical Jump")
        {
            _clownRigidbody.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
        }

        // momentumJump
        if (_classes[_currentClass] == "momentum Jump")
        {
            _clownRigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
        }

        // ClownDirJumpExample
        if (_classes[_currentClass] == "Clown Direction Jump")
        {
            tutorialGround.SetActive(true);
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            if (Input.GetKeyDown(KeyCode.W))
            {
                _wheelRigidbody.constraints = RigidbodyConstraints2D.None;
            }
        }  
        
        // Full Control
        if (_classes[_currentClass] == "Full Control")
        {
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
        }

        // Begin
        if (_classes[_currentClass] == "Begin")
        {
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            //_clownRigidbody.constraints = RigidbodyConstraints2D.FreezeAll;
            //_wheelRigidbody.constraints = RigidbodyConstraints2D.FreezeAll;
            EventManager.TriggerEvent("Freeze", null);
            uiPoints.SetActive(true);
            _currentClass++;
        }
    }
    
    private void UpdateInstructions()
    {
        
        _instructions[_currentClass].SetActive(false);
        _currentClass++;
        _instructions[_currentClass].SetActive(true);
    }
    

    private void ResetTransform(Transform t)
    {
        t.localPosition = Vector3.zero;
        t.rotation = Quaternion.identity;
    }
    
    private IEnumerator FadeOut(TextMeshProUGUI display, float fadeDuration)
    {
        var currentTime = 0f;
        while (currentTime < fadeDuration)
        {
            var alpha = Mathf.Lerp(1f, 0f, currentTime / fadeDuration);
            display.color = new Color(display.color.r, display.color.g, display.color.b, alpha);
            currentTime += Time.deltaTime;
            yield return null;
        }
        yield break;
    }
    
    private IEnumerator FadeIn(TextMeshProUGUI display, float fadeDuration)
    {
        var currentTime = 0f;
        while (currentTime < fadeDuration)
        {
            var alpha = Mathf.Lerp(0f, 1f, currentTime / fadeDuration);
            display.color = new Color(display.color.r, display.color.g, display.color.b, alpha);
            currentTime += Time.deltaTime;
            yield return null;
        }
        yield break;
    }
    
    /*private string _skipToNextClass = "Click space when ready to continue";

    private string[] _instructions = new string[]
    {
        "Welcome, press the Space key to start",
        
        "Use the left and Right arrows to Stabilize the clown",
        
        "Use the A and D keys to control the unicycle",
        
        "Now let's try it together",
        
        "Great. Now, Use the W key to Jump",
        
        "The jumping direction will come naturally with the direction of the movement." +
        "\nUse the A and D keys to push the unicycle and increase your momentum, and than press W to jump." +
        "\nGive it a few tries",
        
        "Fantastic. Were almost done." +
        "\nNow, when moving slowly, you can control the direction of the jump by adjusting the direction of the Clown." +
        "\nUse the left and Right arrows to direct the clown, and than click the W key to jump",

        "Now try the controller with full control over the character",
        
        "Beware of deadly objects, and always watch your head",
        
        "You're ready. Press space to begin"
    };*/
    
    /*private IEnumerator ChangeInstructions()
{
    StartCoroutine(FadeOut(instructions, _InstructionFadeRate));
    _currentClass++;
    _currentInstruction++;
    yield return new WaitForSeconds(_InstructionFadeRate);
    instructions.text = _instructions[_currentInstruction];
    StartCoroutine(FadeIn(instructions, _InstructionFadeRate));
}*/
    
}