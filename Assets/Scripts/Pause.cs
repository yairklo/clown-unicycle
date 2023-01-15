using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pause : MonoBehaviour
{
    private bool isPaused;

    [SerializeField] private GameObject pauseUI;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                QuitGame();
                return;
            }
            isPaused = true;
            EventManager.TriggerEvent("Freeze", null);
            pauseUI.SetActive(true);
            return;
        }

        if (isPaused & (Input.GetKeyDown(KeyCode.A) | Input.GetKeyDown(KeyCode.D) | 
                        Input.GetKeyDown(KeyCode.LeftArrow) | Input.GetKeyDown(KeyCode.W) | 
                        Input.GetKeyDown(KeyCode.RightArrow)))
        {
            isPaused = false;
            EventManager.TriggerEvent("UnFreeze", null);
            pauseUI.SetActive(false);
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
