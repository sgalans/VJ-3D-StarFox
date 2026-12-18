using UnityEngine;

// Va a la Directional Light. Dins del castell, que té sostre, el sol no fa ombres, perquè
// les llibreries, les escales i el cotxe en feien a terra com si fossin a fora.
// En sortir del castell les ombres tornen.
public class CastleShadows : MonoBehaviour
{
    public Light sun;                    // la Directional Light, arrossegada a l'Inspector
    public RailMover railMover;          // el RailAnchor, arrossegat a l'Inspector
    public float castleStart = 3345f;    // metres de raïl on comença el passadís cobert (el pati és a l'aire lliure)
    public float castleEnd = 5889f;      // on s'acaba el castell

    void Update()
    {
        float distance = railMover.GetDistance();

        // Dins del castell el sol no fa ombres, i a fora sí.
        if (distance > castleStart && distance < castleEnd)
            sun.shadows = LightShadows.None;
        else
            sun.shadows = LightShadows.Soft;
    }
}
