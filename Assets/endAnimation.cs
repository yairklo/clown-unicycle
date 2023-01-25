using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class endAnimation : MonoBehaviour
{
    [SerializeField] private GameObject player;

    [SerializeField] private GameObject UIEndScreen;

    [SerializeField] private GameObject UIPoint;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TurnOffPlayer()
    {
        player.SetActive(false);
    }

    public void TurnOnUIEndScreen()
    {
        UIPoint.SetActive(false);
        UIEndScreen.SetActive(true);
    }
}
