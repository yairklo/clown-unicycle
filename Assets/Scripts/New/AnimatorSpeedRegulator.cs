using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorSpeedRegulator : MonoBehaviour
{

    public Rigidbody2D wheel;
    private Animator _animator;
    [SerializeField] private float speedmul = 1;
    [SerializeField] private ResetPlayers2 _resetPlayers2;

    private const float _regulator = 10;
    // Start is called before the first frame update
    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        _animator.SetFloat("Speed", wheel.velocity.x * speedmul);
        _animator.SetFloat("AbsSpeed", Mathf.Abs(wheel.velocity.x * speedmul));
        _animator.SetBool("isDead", _resetPlayers2.IsDead());

    }
}
