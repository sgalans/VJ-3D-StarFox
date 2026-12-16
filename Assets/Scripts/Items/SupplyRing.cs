using UnityEngine;

// Supply Ring: un anell platejat que recupera part de l'escut.
public class SupplyRing : Pickup
{
    public int shieldAmount = 30;

    protected override void Apply(GameObject ship)
    {
        ship.GetComponent<PlayerHealth>().AddShield(shieldAmount);
        AudioManager.Play(Sfx.PickupShield);
    }
}
