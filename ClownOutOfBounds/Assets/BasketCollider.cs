using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasketCollider : MonoBehaviour
{
    private const float Pi = Mathf.PI;
    private EdgeCollider2D _edgeCollider2D;

    private void Awake()
    {
        _edgeCollider2D = GetComponent<EdgeCollider2D>();
        _edgeCollider2D.SetPoints(DrawCollider(100));
    }
    
    List<Vector2> DrawCollider(int steps, float radius = 0.5f, float height = 1)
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
}
