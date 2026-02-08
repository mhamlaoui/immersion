using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void SetEasy()
    {
        PlayerPrefs.SetString("difficulty", "easy");
    }

    public void SetNormal()
    {
        PlayerPrefs.SetString("difficulty", "Medium");
    
    }

    public void SetHard()
    {
        PlayerPrefs.SetString("difficulty", "hard");
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }
}
