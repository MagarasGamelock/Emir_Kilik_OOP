// CHILD CLASS: Pickup'tan miras alir. Cani ARTIRIR.
public class HealthPotion : Pickup
{
    protected override void Apply(PlayerController player)
    {
        base.Apply(player);   // once Pickup'in Apply'i calisir (Console'a yazar)
        player.Heal(amount);  // sonra cani artirir
    }
}
