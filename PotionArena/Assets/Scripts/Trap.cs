// CHILD CLASS: Pickup'tan miras alir. Cani AZALTIR.
// Trap objelerinde Inspector'da destroyOnTouch kapali, tuzak yok olmaz.
public class Trap : Pickup
{
    protected override void Apply(PlayerController player)
    {
        player.TakeDamage(amount);
    }
}
