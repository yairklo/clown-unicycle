using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartGame : MonoBehaviour
{
    [SerializeField] private GameObject players;

    [SerializeField] private GameObject uiPoints;
    // Start is called before the first frame update
    void Start()
    {
        
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKey)
        {
            players.SetActive(true);
            uiPoints.SetActive(true);
            gameObject.SetActive(false);
        }
        
    }
}
