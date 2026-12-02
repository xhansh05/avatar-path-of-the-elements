using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        AudioManager.Instance?.PlayUiClick();
        AudioManager.Instance?.PlayLevelMusic();
        SceneManager.LoadScene("GameScene");
    }

    public void QuitGame()
    {
        AudioManager.Instance?.PlayUiClick();
        Debug.Log("Game is quitting...");
        Application.Quit();
    }
}