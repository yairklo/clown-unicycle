using UnityEngine;
using UnityEngine.SceneManagement;



public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject startMenu;
    [SerializeField] private ResetPlayers1 _players;
    [SerializeField] private GameObject rulesImage;
    public void PlayGame()
    {
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        startMenu.SetActive(false);
        _players.ResetPlayer();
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

    public void RulesButton(){
        rulesImage.SetActive(true);
    }
}
