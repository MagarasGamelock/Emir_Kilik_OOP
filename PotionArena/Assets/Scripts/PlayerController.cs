using UnityEngine;
using UnityEngine.InputSystem;

// MAIN CHARACTER: oyuncunun klavye ile kontrol ettigi kup.
// Korunan deger (protected value) = health (can).
public class PlayerController : MonoBehaviour
{
    // Inspector'dan ayarlanan degerler. private + [SerializeField] => public field yok.
    [SerializeField] private string playerName = "Hero";
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float moveSpeed = 5f;

    // DATA CLASS nesnesi (Start icinde new ile olusturulur)
    private PlayerStats stats;

    // Korunan degerin kendisi
    private int health;

    // PROPERTY + GUARD: setter degeri 0'in altina ve maxHealth'in ustune cikarmaz.
    // set private: can sadece TakeDamage / Heal metodlariyla degisir.
    public int Health
    {
        get { return health; }
        private set
        {
            if (value < 0)
            {
                health = 0;
            }
            else if (value > stats.MaxHealth)
            {
                health = stats.MaxHealth;
            }
            else
            {
                health = value;
            }
        }
    }

    // CALCULATED PROPERTY (get only): ayri bir alan yok, health'ten hesaplanir.
    public bool IsAlive
    {
        get { return health > 0; }
    }

    // MonoBehaviour'da constructor kullanilmaz, baslangic degerleri Start() icinde verilir.
    private void Start()
    {
        stats = new PlayerStats(playerName, maxHealth, moveSpeed);
        Health = stats.MaxHealth;
        Debug.Log(stats.PlayerName + " started with " + Health + " health.");
    }

    // Her frame klavye girdisini okur ve oyuncuyu hareket ettirir.
    private void Update()
    {
        if (!IsAlive)
        {
            return; // oyuncu olduyse hareket etmez
        }

        Keyboard keyboard = Keyboard.current; // yeni Input System ile klavye
        if (keyboard == null)
        {
            return;
        }

        float x = 0f;
        float z = 0f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x = x + 1f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x = x - 1f;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) z = z + 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) z = z - 1f;

        Vector3 direction = new Vector3(x, 0f, z).normalized; // capraz giderken hizlanmasin
        transform.Translate(direction * stats.MoveSpeed * Time.deltaTime);
    }

    // Tuzak (Trap) bu metodu cagirir -> degeri AZALTIR
    public void TakeDamage(int amount)
    {
        if (!IsAlive)
        {
            return;
        }

        Health = Health - amount;
        Debug.Log("Ouch! Health: " + Health);

        if (!IsAlive)
        {
            Debug.Log("GAME OVER");
        }
    }

    // Iksir (HealthPotion) bu metodu cagirir -> degeri ARTIRIR
    public void Heal(int amount)
    {
        if (!IsAlive)
        {
            return;
        }

        Health = Health + amount;
        Debug.Log("Healed! Health: " + Health);
    }

    // Ekranin sol ustunde basit bir yazi (asset gerektirmez)
    private void OnGUI()
    {
        if (stats == null)
        {
            return;
        }

        string text = stats.PlayerName + "  Health: " + Health + " / " + stats.MaxHealth;
        if (!IsAlive)
        {
            text = text + "   GAME OVER";
        }
        GUI.Label(new Rect(10, 10, 400, 30), text);
    }
}
