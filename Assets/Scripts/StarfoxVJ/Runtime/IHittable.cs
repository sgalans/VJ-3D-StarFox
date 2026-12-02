using System;
using StarfoxVJ.Logic;
using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>Anything a laser or bomb can damage.</summary>
    public interface IHittable
    {
        Team Team { get; }
        void Hit(int damage, Vector3 point);
    }
}
