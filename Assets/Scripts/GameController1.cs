using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController1 : MonoBehaviour
{
    [SerializeField] private GameObject uiPoints;
    [SerializeField] private GameObject uiStoryScreen;
    [SerializeField] private GameObject tutorial;
    [SerializeField] private GameObject uiStart;
    private bool firstClick = true;
    private bool gameOn = false;
    
    public bool GameOn => gameOn;

    public string CurrentScreen
    {
        get
        {
            if (!gameOn) return firstClick ? "title" : "story";
            if (tutorial.activeSelf) return "tutorial";
            return uiPoints.activeSelf ? "playing" : "finished";
        }
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    private void Awake()
    {
        gameObject.AddComponent<WebGLControls>();
    }
#endif

    // Update is called once per frame
    void Update()
    {
        if (VirtualKeys.GetKey(KeyCode.Escape) & !gameOn)
        {
            QuitGame();
            return;
        }
        if (VirtualKeys.AnyKey & firstClick & !gameOn)
        {
            firstClick = false;
            uiStoryScreen.SetActive(true);
            //uiPoints.SetActive(true);
            uiStart.SetActive(false);
            return;
        }
        if (VirtualKeys.AnyKeyDown & !firstClick & !gameOn){
            uiStoryScreen.SetActive(false);
            tutorial.SetActive(true);
            gameOn = true;
            //uiPoints.SetActive(true);
        }

    }

    public void QuitGame()
    {
        // Quit doesn't happen in the unity program, so just to let us know
        // the the quit worked we add a debug.log message.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}

