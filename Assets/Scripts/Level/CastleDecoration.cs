using UnityEngine;

// Repeteix un mateix objecte (una torxa, un estendard, una llibreria...) a les dues
// parets d'un tros del castell, cada tants metres.
// N'hi ha un per a cada tipus de decoració, i tots fan servir aquest mateix script
// amb un prefab i unes distàncies diferents.
public class CastleDecoration : MonoBehaviour
{
    public RailPath railPath;
    public GameObject prefab;            // ha de mirar cap a la seva Z, que serà el centre del passadís

    public float fromDistance = 0f;      // metres de raïl on va el primer
    public float toDistance = 400f;      // a partir d'aquí ja no se'n posen més
    public float spacing = 24f;          // metres entre un i el següent
    public float sideDistance = 13.5f;   // metres del raïl cap al costat, la paret és a 14
    public float height = 0f;            // alçada, 0 és la del raïl i -10 el terra

    void Start()
    {
        // Avancem pel raïl a salts, i a cada parada en posem un a cada costat.
        for (float d = fromDistance; d < toDistance; d += spacing)
        {
            Create(d, 1f);    // paret dreta
            Create(d, -1f);   // paret esquerra
        }
    }

    void Create(float d, float side)
    {
        // Cap on és la dreta del raïl en aquest punt. A les corbes va canviant.
        Vector3 right = railPath.GetRotation(d) * Vector3.right;

        // Ens apartem del raïl cap a la paret i pugem fins a l'alçada que toca.
        Vector3 position = railPath.GetPosition(d) + right * side * sideDistance + Vector3.up * height;

        // El de la paret dreta ha de mirar cap a l'esquerra, i al revés.
        Quaternion rotation = Quaternion.LookRotation(-right * side);

        // L'escala no la canviem, és la que té el prefab.
        Instantiate(prefab, position, rotation, transform);
    }
}
