using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Tuturial : MonoBehaviour
{
    
    public TextMeshProUGUI instructions;
    public TextMeshProUGUI readyToContinue;
    
    private NewKiller killer;
    private Vector3 _startPosition;
    
    public GameObject clown;
    public GameObject wheel;

    private string[] _classes = new string[]
    {
        "Welcome",
        "Stabilize",
        "Move",
        "FullControl",
        "VerticalJump",
        "ClownDirJump",
        "MomentumJump"
    };
        
    private int  _currentClass = 0;
    
    private int _currentInstruction = 0;

    private string _skipToNextClass = "Click space when ready to continue";
    
    private string[] _instructions = new string[] { "Welcome, press any key to start",
                                                    "Use the A and D keys to Stabilize the clown",
                                                    "Use the left and Right arrows to control the unicycle",
                                                    "Now let's try the both",
                                                    "Good. Now, Use the W key to Jump",
                                                    "The jumping direction will come naturally with the direction of the movement",
                                                    "Give it a try",
                                                    "When moving slowly, you can control the direction of the jump using the Clown",
                                                    "Give it a try",
                                                    "Beware of deadly objects, and always watch your head",
                                                    "Keep conscious of collectibles",
                                                    "You're ready. Press space to begin"
    };
    
    // Start is called before the first frame update
    void Start()
    {
        
        _startPosition = killer.GetStartPosition();
        
        instructions.text = _instructions[_currentInstruction];
        readyToContinue.text = _skipToNextClass;

    }

    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetKey(KeyCode.Space))
        {
        }

        if (Input.anyKey  && _classes[_currentClass] == "Welcome")
        {
            _currentClass++;
            _currentInstruction++;
            UpdateInstructions(_instructions[_currentInstruction]);
        }
    }


    private void UpdateInstructions(string nextInstruction)
    {
        instructions.text = nextInstruction;
    }
    
}
