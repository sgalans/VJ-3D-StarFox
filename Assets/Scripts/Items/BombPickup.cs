using UnityEngine;

// Bomba extra: suma una bomba a les que porta la nau.
public class BombPickup : Pickup
{
    protected override void Apply(GameObject ship)
    {
        ship.GetComponent<PlayerShooting>().AddBomb();
        AudioManager.Play(Sfx.PickupBomb);
    }
}
