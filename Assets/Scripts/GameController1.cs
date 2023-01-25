using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController1 : MonoBehaviour
{
    [SerializeField] private GameObject uiPoints;
    [SerializeField] private GameObject uiStoryScreen;
    [SerializeField] private GameObject tutorial;
    [SerializeField] private GameObject uiStart;
    private bool firstClick = true;
    private bool gameOn = false;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Escape) & !gameOn)
        {
            QuitGame();
            return;
        }
        if (Input.anyKey & firstClick & !gameOn)
        {
            firstClick = false;
            uiStoryScreen.SetActive(true);
            //uiPoints.SetActive(true);
            uiStart.SetActive(false);
            return;
        }
        if (Input.anyKeyDown & !firstClick & !gameOn){
            uiStoryScreen.SetActive(false);
            tutorial.SetActive(true);
            gameOn = true;
            //uiPoints.SetActive(true);
        }

        if (gameOn & Input.GetKey(KeyCode.Escape))
        {
            SceneManager.LoadScene(0);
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

