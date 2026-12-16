using UnityEngine;

// Laser upgrade: un cristall blau que puja un nivell el làser de la nau.
public class LaserUpgrade : Pickup
{
    protected override void Apply(GameObject ship)
    {
        ship.GetComponent<PlayerShooting>().UpgradeLaser();
        AudioManager.Play(Sfx.PickupLaser);
    }
}
