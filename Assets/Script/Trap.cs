using UnityEngine;

public class Trap : MonoBehaviour
{
    public PlayerHealth playerHealth;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerShield shield = other.GetComponent<PlayerShield>();

            if (shield != null && shield.shieldActive)
            {
                return;
            }

            playerHealth.health -= 10;
        }
    }
}