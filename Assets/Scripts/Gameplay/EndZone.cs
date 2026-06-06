using UnityEngine;

public class EndZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // notify death manager 
            FindFirstObjectByType<DeathManager>().EndGame();
        }
    }
}

