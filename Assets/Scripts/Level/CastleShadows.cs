using UnityEngine;

// Va a la Directional Light. Dins del castell el sol no fa ombres, perquè té sostre.
public class CastleShadows : MonoBehaviour
{
    public Light sun;
    public RailMover railMover;
    public float castleStart = 3345f;    // inici del passadís cobert
    public float castleEnd = 5889f;

    void Update()
    {
        float distance = railMover.GetDistance();

        if (distance > castleStart && distance < castleEnd)
            sun.shadows = LightShadows.None;
        else
            sun.shadows = LightShadows.Soft;
    }
}
