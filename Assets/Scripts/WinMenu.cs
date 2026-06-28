using UnityEngine;
using UnityEngine.SceneManagement;

public class WinMenu : MonoBehaviour
{
    public void PlayAgain()
    {
        SceneManager.LoadScene("level1");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}