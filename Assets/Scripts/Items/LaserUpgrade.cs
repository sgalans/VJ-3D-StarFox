using UnityEngine;

// Laser upgrade: puja un nivell el làser.
public class LaserUpgrade : Pickup
{
    protected override void Apply(GameObject ship)
    {
        ship.GetComponent<PlayerShooting>().UpgradeLaser();
        AudioManager.Play(Sfx.PickupLaser);
    }
}
