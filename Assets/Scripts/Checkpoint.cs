using UnityEngine;

public class CheckpointTeleport : MonoBehaviour
{
    public Transform tujuan;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            other.transform.position =
                tujuan.position;
        }
    }
}