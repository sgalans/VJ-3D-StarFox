using System;
using StarfoxVJ.Logic;
using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>Solid scenery (buildings, ground, obstacles). Hurts the ship on contact and stops lasers.</summary>
    public class Obstacle : MonoBehaviour
    {
        public int contactDamage = 10;
    }
}
