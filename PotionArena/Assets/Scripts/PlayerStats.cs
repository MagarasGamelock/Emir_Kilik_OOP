// DATA CLASS: normal bir C# sinifi (MonoBehaviour DEGIL).
// Oyuncunun baslangic degerlerini bir arada tutar.
// Oyunda "new PlayerStats(...)" ile bir nesnesi olusturulur (PlayerController.Start icinde).
public class PlayerStats
{
    // private alanlar: disaridan dogrudan erisilemez
    private string playerName;
    private int maxHealth;
    private float moveSpeed;

    // Parametreli constructor: nesne olusturulurken degerler verilir
    public PlayerStats(string playerName, int maxHealth, float moveSpeed)
    {
        this.playerName = playerName;
        this.maxHealth = maxHealth;
        this.moveSpeed = moveSpeed;
    }

    // Sadece okunabilen (get only) property'ler
    public string PlayerName
    {
        get { return playerName; }
    }

    public int MaxHealth
    {
        get { return maxHealth; }
    }

    public float MoveSpeed
    {
        get { return moveSpeed; }
    }
}
