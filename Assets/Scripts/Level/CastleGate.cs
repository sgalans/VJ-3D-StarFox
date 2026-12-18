using UnityEngine;

// Reixes de la porta del castell. Pugen quan s'acosta el jugador i baixen quan
// ja és lluny, així si mor i torna les troba tancades.
// No fan mal, sempre estan obertes quan arriba la nau.
public class CastleGate : MonoBehaviour
{
    public Transform[] harrows;
    public float openDistance = 110f;
    public float openTime = 2.5f;
    public float closedHeight = -0.39f;  // alçada local tancada
    public float openedHeight = 0.36f;   // i oberta

    Transform player;
    float opened = 0f;                   // 0 tancada, 1 oberta

    void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
            player = playerObject.transform;

        PlaceHarrows();
    }

    void Update()
    {
        if (player == null)
            return;

        float target = 0f;
        if (Vector3.Distance(transform.position, player.position) < openDistance)
            target = 1f;

        opened = Mathf.MoveTowards(opened, target, Time.deltaTime / openTime);
        PlaceHarrows();
    }

    void PlaceHarrows()
    {
        // SmoothStep perquè arrenqui i freni suau.
        float height = Mathf.SmoothStep(closedHeight, openedHeight, opened);

        for (int i = 0; i < harrows.Length; i++)
        {
            Vector3 position = harrows[i].localPosition;
            position.y = height;
            harrows[i].localPosition = position;
        }
    }
}
