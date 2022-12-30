using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    public Text pointsText;
    
    // This function should be called when game over condition occurs, and should get score.
    public void Setup(int score)
    {
        gameObject.SetActive(true);
        pointsText.text = score.ToString() + " POINTS";
    }
    
    public void RestartButton()
    {
        SceneManager.LoadScene("NatansClownCopy");
    }

    public void ExitButton()
    {
        SceneManager.LoadScene("StartMenu");
    }
}
