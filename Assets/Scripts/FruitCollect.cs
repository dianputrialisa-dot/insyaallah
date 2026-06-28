using UnityEngine;

public class FruitCollect : MonoBehaviour
{
    public static int score = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            score++;

            Debug.Log("Buah terkumpul : " + score);

            Destroy(gameObject);
        }
    }
}