using UnityEngine;

// BASE CLASS: oyuncuya etki eden her seyin (tuzak, iksir) ortak sinifi.
// Dokunma kodu (OnTriggerEnter, GetComponent, Destroy) SADECE burada, bir kere yazili.
// Cocuk siniflar sadece Apply metodunu override edip "ne olacagini" soyler.
public class Pickup : MonoBehaviour
{
    // protected: cocuk siniflar (Trap, HealthPotion) bu alanlari kullanabilir,
    // ama baska siniflar erisemez.
    [SerializeField] protected int amount = 10;           // ne kadar etki edecek (hasar veya iyilesme)
    [SerializeField] protected bool destroyOnTouch = true; // dokununca yok olsun mu?

    // Oyuncu bu objenin trigger'ina girince Unity bunu cagirir.
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            Apply(player); // hangi cocuk siniftaysa ONUN Apply'i calisir

            if (destroyOnTouch)
            {
                Destroy(gameObject);
            }
        }
    }

    // VIRTUAL: cocuk siniflar bu metodu override edip degistirebilir.
    // Temel davranis: sadece Console'a ne oldugunu yazar.
    protected virtual void Apply(PlayerController player)
    {
        Debug.Log(gameObject.name + " touched the player.");
    }
}
