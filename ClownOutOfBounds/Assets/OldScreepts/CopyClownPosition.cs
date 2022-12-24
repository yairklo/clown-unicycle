using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CopyClownPosition : MonoBehaviour
{
    public GameObject clown;
    private Transform _clownTransform;
    // Start is called before the first frame update
    void Awake()
    {
        _clownTransform = clown.GetComponent<Transform>();

    }

    // Update is called once per frame
    void Update()
    {
        transform.position = _clownTransform.position;
    }
}
