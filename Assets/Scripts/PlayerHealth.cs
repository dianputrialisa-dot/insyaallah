using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int nyawa = 3;

    public void KurangiNyawa(int damage)
    {
        nyawa -= damage;

        if (nyawa <= 0)
        {
            SceneManager.LoadScene("GameOver");
        }
    }
}