using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using TMPro;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class Tuturial : MonoBehaviour
{
    
    public TextMeshProUGUI instructions;
    public TextMeshProUGUI readyToContinue;
    
    private Vector3 _startPosition;
    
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
        "Full Control",
        "Vertical Jump",
        "momentum Jump",
        "Clown Direction Jump",
        "Full Jump",
        "Deadly Objects",
        "collectibles",
        "Begin"
        
    };
        
    private int  _currentClass = 0;
    
    private int _currentInstruction = 0;

    private string _skipToNextClass = "Click space when ready to continue";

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
        "press the W key for demonstration",

        "now with full control",
        
        "Beware of deadly objects, and always watch your head",
        
        "Keep conscious of collectibles",
        
        "You're ready. Press space to begin"
    };

    private bool _forceAdded = false;

    private bool _explanationMode = true;
    
    // Start is called before the first frame update
    void Start()
    {
        _killer = clown.GetComponent<NewKiller>();
        _startPosition = _killer.GetStartPosition();
        _killer.SetWithoutDeath(true);

        _wheelRigidbody = wheel.GetComponent<Rigidbody2D>();
        _wheelTransform = wheel.GetComponent<Transform>();
        _wheelControl = wheel.GetComponent<WheelControl>();
        _wheelControl.SetJumpMode(true);
        
        _clownRigidbody = clown.GetComponent<Rigidbody2D>();
        _clownTransform = clown.GetComponent<Transform>();
        
        _clownRigidbody.bodyType = RigidbodyType2D.Kinematic;
        _wheelRigidbody.bodyType = RigidbodyType2D.Kinematic;
        
        instructions.text = _instructions[_currentInstruction];
        readyToContinue.text = "";
    }
    
    // Update is called once per frame
    void Update()
    {
        // Skip
        if (Input.GetKeyDown(KeyCode.Space) & _classes[_currentClass] != "Welcome")
        {
            _wheelControl.SetJumpMode(true);
            ResetTransform(_clownTransform);
            ResetTransform(_wheelTransform);
            _clownRigidbody.constraints = RigidbodyConstraints2D.None;
            _wheelRigidbody.constraints = RigidbodyConstraints2D.None;
            _clownRigidbody.bodyType = RigidbodyType2D.Kinematic;
            _wheelRigidbody.bodyType = RigidbodyType2D.Kinematic;
            _currentClass++;
            _currentInstruction++;
            UpdateInstructions(_instructions[_currentInstruction]);
            _forceAdded = false;
        }
        
        // Welcome
        if (Input.GetKeyDown(KeyCode.Space) && _classes[_currentClass] == "Welcome")
        {
            _currentClass++;
            _currentInstruction++;
            UpdateInstructions(_instructions[_currentInstruction]);
            readyToContinue.text = _skipToNextClass;  // TODO Function
        }
        
        // Stabilize
        if (_classes[_currentClass] == "Stabilize")
        {
            //_explanationMode = false;
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow))
            {
                _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            }
        }
        
        // Move
        if (_classes[_currentClass] == "Move")
        {
            // TODO DISABLE JUMP
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _clownRigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
        }
        
        // FullControl
        if (_classes[_currentClass] == "Full Control")
        {
            // TODO DISABLE JUMP
            _clownRigidbody.constraints = RigidbodyConstraints2D.None;
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
        }
        
        // VerticalJump
        if (_classes[_currentClass] == "Vertical Jump")
        {
            _wheelControl.SetJumpMode(false);
            _clownRigidbody.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
        }
        
        
        // momentumJump
        if (_classes[_currentClass] == "momentum Jump")
        {
            _wheelControl.SetJumpMode(false);
            _clownRigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
        }    
        
        
        // ClownDirJumpExample
        if (_classes[_currentClass] == "Clown Direction Jump Example")
        {
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _wheelControl.SetJumpMode(false);
            if (Input.GetKeyDown(KeyCode.W))
            {
                _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
            }
        }  
    }







    private void UpdateInstructions(string nextInstruction)
    {
        instructions.text = nextInstruction;
    }
    private void ResetTransform(Transform t)
    {
        t.localPosition = Vector3.zero;
        t.rotation = Quaternion.identity;
    }

    private void FreezeWheel()
    {
        _wheelRigidbody.constraints = RigidbodyConstraints2D.FreezeAll;
    }
    
    private void UnfreezeWheel()
    {
        _wheelRigidbody.constraints = RigidbodyConstraints2D.None;
    }
    
    private void FreezeClown()
    {
        _clownRigidbody.constraints = RigidbodyConstraints2D.FreezeAll;
    }
    
    private void UnfreezeClown()
    {
        _wheelRigidbody.constraints = RigidbodyConstraints2D.None;
    }
}