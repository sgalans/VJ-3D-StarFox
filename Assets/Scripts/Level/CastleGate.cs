using UnityEngine;

// Porta de la muralla: els rastells (les reixes) estan baixats i pugen quan s'acosta
// el jugador. Quan ja és lluny es tornen a tancar, i així si mor i torna a passar
// per aquí els troba tancats una altra vegada.
// No fan mal, perquè sempre s'acaben d'obrir abans que arribi la nau.
public class CastleGate : MonoBehaviour
{
    public Transform[] harrows;
    public float openDistance = 110f;    // metres del jugador a partir dels quals s'obre
    public float openTime = 2.5f;        // segons que triga a obrir-se
    public float closedHeight = -0.39f;  // alçada local del rastell quan toca a terra
    public float openedHeight = 0.36f;   // i quan deixa tot el pas lliure

    Transform player;
    float opened = 0f;                   // 0 = tancada, 1 = oberta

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

        // Cap al valor que toca a poc a poc, i es pot aturar i girar a mig camí.
        opened = Mathf.MoveTowards(opened, target, Time.deltaTime / openTime);
        PlaceHarrows();
    }

    void PlaceHarrows()
    {
        // SmoothStep fa que arrenqui i freni suaument, com una reixa que pesa molt.
        float height = Mathf.SmoothStep(closedHeight, openedHeight, opened);

        for (int i = 0; i < harrows.Length; i++)
        {
            Vector3 position = harrows[i].localPosition;
            position.y = height;
            harrows[i].localPosition = position;
        }
    }
}
