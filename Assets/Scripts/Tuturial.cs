using TMPro;
using UnityEngine;

public class Tuturial : MonoBehaviour
{
    public GameObject canvas;
    private GameObject[] _instructions = new GameObject[5];
    public GameObject ReadyToContinue;
    //public GameObject tutorialGround;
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
        "Stabilize",
        "Move",
        "Half Full Control",
        "Full Control",
        "Begin",
        "Start"
    };
    
    private int  _currentClass = 0;
    
    // Start is called before the first frame update
    void Start()
    {
        ui.SetActive(false);
        for (int i = 0; i < _instructions.Length; i++)
        {
            _instructions[i] = canvas.transform.GetChild(i).gameObject;
        }
        _instructions[_currentClass].SetActive(true);
        UpdateControlHints();
        //tutorialGround.SetActive(false);
        _killer = clown.GetComponent<NewKiller>();
        _killer.SetWithoutDeath(true);

        _wheelRigidbody = wheel.GetComponent<Rigidbody2D>();
        _wheelTransform = wheel.GetComponent<Transform>();
        _wheelControl = wheel.GetComponent<WheelControl>();
        _wheelControl.ZeroJumpSpeed();

        _clownRigidbody = clown.GetComponent<Rigidbody2D>();
        _clownTransform = clown.GetComponent<Transform>();
        
        _clownRigidbody.bodyType = RigidbodyType2D.Kinematic;
        _wheelRigidbody.bodyType = RigidbodyType2D.Kinematic;
    }
    
    private static readonly string[] PhoneLessons =
    {
        "Tilt left or right to balance. Pause to recalibrate.",
        "Hold Left or Right to ride",
        "Try moving and tilting together",
        "Tap Jump to leap",
        "You're ready. Tap Next to begin"
    };

    private readonly string[] keyboardLessons = new string[PhoneLessons.Length];
    private readonly float[] keyboardSizes = new float[PhoneLessons.Length];
    private bool showingPhoneHints;

    // A keyboard press can switch a coarse-pointer device mid-lesson.
    private void UpdateControlHints()
    {
        ReadyToContinue.SetActive(!VirtualKeys.TouchEnabled && _currentClass < _instructions.Length);
        if (showingPhoneHints == VirtualKeys.TouchEnabled) return;

        showingPhoneHints = VirtualKeys.TouchEnabled;
        for (int i = 0; i < _instructions.Length; i++)
        {
            TMP_Text label = _instructions[i].GetComponent<TMP_Text>();
            if (showingPhoneHints)
            {
                keyboardLessons[i] = label.text;
                keyboardSizes[i] = label.fontSize;
            }
            label.text = showingPhoneHints ? PhoneLessons[i] : keyboardLessons[i];
            label.fontSize = showingPhoneHints ? 54 : keyboardSizes[i];
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (showingPhoneHints != VirtualKeys.TouchEnabled) UpdateControlHints();

        // Skip
        if (VirtualKeys.GetKeyDown(KeyCode.Space) && _classes[_currentClass] != "Start")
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
            //tutorialGround.SetActive(false);
            _killer.SetWithoutDeath(true);
            _wheelControl.ResetJumpSpeed();
            _wheelControl.ActivateHorizontalJump();
        }
        
        if (VirtualKeys.GetKeyDown(KeyCode.Space) && _classes[_currentClass] == "Start")
        {
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _killer.UndoKillMe();
            _killer.SetWithoutDeath(false);
            ui.SetActive(true);
            gameObject.SetActive(false);
        }

        // Stabilize
        if (_classes[_currentClass] == "Stabilize")
        {
            if (VirtualKeys.GetKey(KeyCode.LeftArrow) || VirtualKeys.GetKey(KeyCode.RightArrow))
            {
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
            _wheelControl.DeactivateHorizontalJump();
        }
        
        // Half Full Control
        if (_classes[_currentClass] == "Half Full Control")
        {
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _wheelControl.ZeroJumpSpeed();
            _wheelControl.DeactivateHorizontalJump();
        }
        
        /*
        // VerticalJump
        if (_classes[_currentClass] == "Vertical Jump")
        {
            _clownRigidbody.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
        }*/

        /*
        // momentumJump
        if (_classes[_currentClass] == "momentum Jump")
        {
            _clownRigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
        }*/
        
        /*
        // ClownDirJumpExample
        if (_classes[_currentClass] == "Clown Direction Jump")
        {
            tutorialGround.SetActive(true);
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
            if (VirtualKeys.GetKeyDown(KeyCode.W))
            {
                _wheelRigidbody.constraints = RigidbodyConstraints2D.None;
            }
        }*/  
        
        // Full Control
        if (_classes[_currentClass] == "Full Control")
        {
            _wheelRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _clownRigidbody.bodyType = RigidbodyType2D.Dynamic;
        }

        // Begin
        if (_classes[_currentClass] == "Begin")
        {
            ReadyToContinue.SetActive(false);
            _clownRigidbody.bodyType = RigidbodyType2D.Static;
            _wheelRigidbody.bodyType = RigidbodyType2D.Static;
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
}