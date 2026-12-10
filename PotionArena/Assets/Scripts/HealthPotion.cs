using UnityEngine;

// INCREASES THE VALUE: oyuncu iksiri alinca cani artar, iksir yok olur.
public class HealthPotion : MonoBehaviour
{
    [SerializeField] private int healAmount = 25;

    // Collider'in "Is Trigger" kutusu isaretli olmali.
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.Heal(healAmount);
            Destroy(gameObject);
        }
    }
}
