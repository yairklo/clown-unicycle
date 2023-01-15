using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartGame : MonoBehaviour
{

    [SerializeField] private GameObject uiPoints;
    // Start is called before the first frame update
    void Start()
    {
        
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            QuitGame();
            return;
        }
        if (Input.anyKey)
        {
            uiPoints.SetActive(true);
            gameObject.SetActive(false);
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
