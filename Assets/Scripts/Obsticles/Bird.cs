using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bird : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float distanceFromClown;
    [SerializeField] private float high;
    [SerializeField] private SpriteRenderer _rendererBird;

    private bool isActive;

    private Action<float> _CheckIfBirdOutOfScreen;
    // Start is called before the first frame update
    void Start()
    {
        StopActivity();
    }

    // Update is called once per frame
    void Update()
    {
        if (isActive)
        {
            transform.position += Vector3.left * (speed * Time.deltaTime);
            _CheckIfBirdOutOfScreen(transform.position.x);
        }   
    }

    internal void Initialize(Action<float> CheckIfBirdOutOfScreen)
    {
        _CheckIfBirdOutOfScreen = CheckIfBirdOutOfScreen;
    }

    

    public void CreateBird(Vector3 clownPosition)
    {
        transform.position = clownPosition + Vector3.right * distanceFromClown +
                             Vector3.up * high;
        Activate();
    }

    public void StopActivity()
    {
        if (isActive & gameObject.activeSelf)
        {
            StartCoroutine(FadeOut(_rendererBird));
            isActive = false;
        }
    }

    private void Activate()
    {
        isActive = true;
        gameObject.SetActive(true);
        Color c = _rendererBird.color;
        _rendererBird.color = new Color(c.r, c.g, c.b, 1);
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("ClownCatalyst"))
        {
            isActive = false;
            StartCoroutine(FadeOut(_rendererBird));
            
        }
    }
    
    private IEnumerator FadeOut(SpriteRenderer renderer)
    {
        Color c = renderer.color;
        for (float i = 0.2f; i >= 0; i -= Time.deltaTime)
        {
            renderer.color = new Color(c.r, c.g, c.b, i * 5);
            yield return null;
        }
        for (float i = 0; i <= 0.2f; i += Time.deltaTime)
        {
            renderer.color = new Color(c.r, c.g, c.b, i * 5);
            yield return null;
        }
        for (float i = 0.2f; i >= 0; i -= Time.deltaTime)
        {
            renderer.color = new Color(c.r, c.g, c.b, i * 5);
            yield return null;
        }
        gameObject.SetActive(false);
    }

}
