using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorSpeedRegulator : MonoBehaviour
{

    public Rigidbody2D wheel;
    private Animator _animator;
    [SerializeField] private float speedmul = 1;
    [SerializeField] private NewKiller _resetPlayers2;
    private const float _regulator = 10;
    private float _maxAnimation = 2.5f;
    private string _stateName1 = "clown_cycling";
    private string _stateName2 = "clown_cycling_back";
    private string[] _states = new string[] {"clown_cycling", "clown_cycling_back"};
    private int _CurrentState = 1;
    private int _previousState = 1;
    private float _prevStateTime;
    private int _animatorSpeedHash = Animator.StringToHash("Speed");
    private int _animatorIsDeadHash = Animator.StringToHash("isDead");
    // Start is called before the first frame update
    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        /*_previousState = _CurrentState;
        var animationState1 = _animator.GetCurrentAnimatorStateInfo(0);
        var stateTime = _animator.GetCurrentAnimatorStateInfo(0).normalizedTime % 1;
        _CurrentState = animationState1.IsName(_states[0]) ? 0 : 1;
        if (_previousState != _CurrentState)
        {
            _animator.Play(_states[_CurrentState], 0, 1 - _prevStateTime + 1);
        }
        _prevStateTime = _animator.GetCurrentAnimatorStateInfo(0).normalizedTime % 1;
        if (Mathf.Abs(wheel.velocity.x * speedmul) >= 0.1f)
        {
            _animator.SetFloat("Speed", wheel.velocity.x * speedmul);
        }*/
        
        /*var animationState2 = _animator.GetCurrentAnimatorStateInfo(0);
        if (animationState2.IsName(_stateName1))
        {
            _previousState = 1;
        }
        else
        {
            _previousState = 2;
        }
        
        
        if (_previousState != _CurrentState)
        {
            //_animator.Play(_animator.GetCurrentAnimatorClipInfo(0)[0].clip.name, 0, myAnimatorClip[0].clip.length - myTime + 1);
        }*/
        
        _animator.SetFloat(_animatorSpeedHash, Mathf.Max(Mathf.Min(wheel.velocity.x * speedmul, _maxAnimation), -_maxAnimation));
        _animator.SetBool(_animatorIsDeadHash, _resetPlayers2.IsDead());  // TODO not every frame
    }
}
