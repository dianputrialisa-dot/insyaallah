using UnityEngine;
using UnityEngine.SceneManagement;

public class finish : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Ada yang menyentuh piala");

        if (other.CompareTag("Player"))
        {
            Debug.Log("MENANG!");

            SceneManager.LoadScene("Win");
        }
    }
}