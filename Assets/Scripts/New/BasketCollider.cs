using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasketCollider : MonoBehaviour
{
    private const float Pi = Mathf.PI;
    private EdgeCollider2D _edgeCollider2D;
    private Rigidbody2D _rigidbody2D;
    private Vector3 startPosition;
    private Vector3 _checkPoint;



    private void Awake()
    {
        _edgeCollider2D = GetComponent<EdgeCollider2D>();
        _edgeCollider2D.SetPoints(DrawCollider(100));
        _rigidbody2D = GetComponent<Rigidbody2D>();
        startPosition = new Vector3(0.388069272f, 1.52371192f, 0);
        //Vector3(5.07696295,-1.93785059,0)
        _checkPoint = Vector3.zero;
    }
    
    List<Vector2> DrawCollider(int steps, float radius = 0.5f, float height = 5)
    {
        List<Vector2> lst = new List<Vector2>();
        //left boundary
        lst.Add(new Vector2(-radius, height));

        //lower half circle
        for (int currentStep = 0; currentStep < steps; currentStep++)
        {
            float circumferenceProgress = (float)currentStep / steps;
            float currentRadian = circumferenceProgress * Pi + Pi;

            float x = Mathf.Cos(currentRadian) * radius;
            float y = Mathf.Sin(currentRadian) * radius;

            Vector2 currentPosition = new Vector2(x, y);
            lst.Add(currentPosition);
        } 
        lst.Add(new Vector2(radius, 0));
        
        //right boundary
        lst.Add(new Vector2(radius, height));
        return lst;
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
        _checkPoint = (Vector3)obj;
    }


    void UnFreeze(object obj)
    {
        _rigidbody2D.constraints = RigidbodyConstraints2D.None;
    }

    private void Reset(object obj)
    {
        transform.position = startPosition + _checkPoint;
        transform.rotation = Quaternion.identity;
    }
}
