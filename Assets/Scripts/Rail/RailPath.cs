using UnityEngine;

// Un tram del raïl. Si turnAngle és 0 és una recta. Si no, és una corba
// (un arc de circumferència) que gira turnAngle graus.
[System.Serializable]
public class RailSegment
{
    public float length = 100f;    // metres, només per a les rectes
    public float turnAngle = 0f;   // graus: positiu = dreta, negatiu = esquerra
    public float radius = 80f;     // radi en metres, només per a les corbes
}

// Camí fix que segueix la nau: una llista de trams rectes i corbes encadenats.
// Donada una distància recorreguda, retorna la posició i l'orientació en aquell punt.
//
// Unir rectes amb arcs de circumferència fa que la direcció no faci salts a les
// unions. A més, la longitud d'un arc es calcula directament (radi · angle), i
// això permet recórrer el camí a velocitat constant mesurant-lo en metres.
public class RailPath : MonoBehaviour
{
    public RailSegment[] segments;

    // Dades de l'inici de cada tram, calculades a Build().
    Vector3[] startPositions;
    float[] startYaws;        // orientació (gir al voltant de Y) en graus
    float[] startDistances;   // distància acumulada on comença el tram
    float totalLength;

    void Awake()
    {
        Build();
    }

    // Quan s'afegeix el component a l'editor, posem un recorregut de prova
    // perquè no calgui omplir la llista a mà.
    void Reset()
    {
        segments = new RailSegment[]
        {
            Straight(200f),
            Curve(90f, 80f),
            Straight(150f),
            Curve(-90f, 80f),
            Straight(200f),
            Curve(-45f, 100f),
            Straight(150f),
            Curve(45f, 100f),
            Straight(200f)
        };
    }

    RailSegment Straight(float length)
    {
        RailSegment s = new RailSegment();
        s.length = length;
        s.turnAngle = 0f;
        return s;
    }

    RailSegment Curve(float angle, float radius)
    {
        RailSegment s = new RailSegment();
        s.turnAngle = angle;
        s.radius = radius;
        return s;
    }

    // Recorre els trams un darrere l'altre i guarda on comença cadascun.
    // El primer tram comença a la posició i l'orientació d'aquest objecte.
    public void Build()
    {
        int n = segments.Length;
        startPositions = new Vector3[n];
        startYaws = new float[n];
        startDistances = new float[n];

        Vector3 position = transform.position;
        float yaw = transform.eulerAngles.y;
        float distance = 0f;

        for (int i = 0; i < n; i++)
        {
            startPositions[i] = position;
            startYaws[i] = yaw;
            startDistances[i] = distance;

            // El final d'aquest tram és l'inici del següent.
            float length = GetSegmentLength(i);
            position = PointInSegment(i, length);
            yaw = yaw + segments[i].turnAngle;
            distance = distance + length;
        }
        totalLength = distance;
    }

    public float GetTotalLength()
    {
        return totalLength;
    }

    // Longitud d'un tram: la de la recta, o la de l'arc (radi · angle en radians).
    float GetSegmentLength(int i)
    {
        RailSegment s = segments[i];
        if (s.turnAngle == 0f)
            return s.length;
        return s.radius * Mathf.Abs(s.turnAngle) * Mathf.Deg2Rad;
    }

    // Busca en quin tram cau una distància.
    int FindSegment(float distance)
    {
        for (int i = segments.Length - 1; i >= 0; i--)
        {
            if (distance >= startDistances[i])
                return i;
        }
        return 0;
    }

    // Posició dins del tram i, després d'haver-hi avançat d metres.
    Vector3 PointInSegment(int i, float d)
    {
        RailSegment s = segments[i];
        Vector3 start = startPositions[i];
        Quaternion startRotation = Quaternion.Euler(0f, startYaws[i], 0f);

        // Recta: avancem d metres en la direcció del tram.
        if (s.turnAngle == 0f)
            return start + startRotation * Vector3.forward * d;

        // Corba: el centre del cercle és a un costat (dreta o esquerra) a distància radi.
        // Fem girar el punt inicial al voltant d'aquest centre.
        float side = Mathf.Sign(s.turnAngle);
        Vector3 center = start + startRotation * Vector3.right * side * s.radius;
        float angle = side * (d / s.radius) * Mathf.Rad2Deg;
        return center + Quaternion.Euler(0f, angle, 0f) * (start - center);
    }

    public Vector3 GetPosition(float distance)
    {
        distance = Mathf.Clamp(distance, 0f, totalLength);
        int i = FindSegment(distance);
        return PointInSegment(i, distance - startDistances[i]);
    }

    // Orientació en un punt: a les rectes és la del tram, i a les corbes
    // va canviant a mesura que avancem per l'arc.
    public Quaternion GetRotation(float distance)
    {
        distance = Mathf.Clamp(distance, 0f, totalLength);
        int i = FindSegment(distance);
        RailSegment s = segments[i];
        float yaw = startYaws[i];

        if (s.turnAngle != 0f)
        {
            float d = distance - startDistances[i];
            yaw = yaw + Mathf.Sign(s.turnAngle) * (d / s.radius) * Mathf.Rad2Deg;
        }
        return Quaternion.Euler(0f, yaw, 0f);
    }

    // Dibuixa el raïl a la vista Scene (no es veu al joc) per poder veure el traçat.
    void OnDrawGizmos()
    {
        if (segments == null || segments.Length == 0)
            return;

        Build();
        Gizmos.color = Color.yellow;
        Vector3 previous = GetPosition(0f);
        for (float d = 5f; d <= totalLength; d += 5f)
        {
            Vector3 current = GetPosition(d);
            Gizmos.DrawLine(previous, current);
            previous = current;
        }
    }
}
