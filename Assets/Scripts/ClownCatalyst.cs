using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClownCatalyst : MonoBehaviour
{
    private List<Transform> _children;
    // Start is called before the first frame update
    void Start()
    {
        foreach(Transform child in transform)
        {
            if (child == null)
            {
                return;
            }
            _children.Add(child);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
