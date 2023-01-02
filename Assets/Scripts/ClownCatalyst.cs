using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClownCatalyst : MonoBehaviour
{
    private List<Transform> _children = new List<Transform>();
    // Start is called before the first frame update
    void Start()
    {
        getChildren(_children);
    }

    private void getChildren(List<Transform> children)
    {
        if (transform.childCount == 0)
        {
            return;
        }
        
        foreach (Transform child in transform)
        {
            children.Add(child);
            getChildren(children); 
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
