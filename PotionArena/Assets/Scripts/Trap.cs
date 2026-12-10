using UnityEngine;

// DECREASES THE VALUE: oyuncu bu tuzaga degince cani azalir.
public class Trap : MonoBehaviour
{
    [SerializeField] private int damage = 20;

    // Collider'in "Is Trigger" kutusu isaretli olmali.
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}
