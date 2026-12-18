using UnityEngine;

// Un tram del raïl. Si turnAngle és 0 és una recta, si no és una corba.
[System.Serializable]
public class RailSegment
{
    public float length = 100f;    // només per a les rectes
    public float turnAngle = 0f;   // positiu dreta, negatiu esquerra
    public float radius = 80f;     // només per a les corbes
}

// El camí de la nau: trams rectes i corbes un darrere l'altre.
// Donada una distància, retorna la posició i l'orientació en aquell punt.
// Amb arcs de circumferència la direcció no fa salts a les unions, i la
// longitud es calcula fàcil (radi per angle).
public class RailPath : MonoBehaviour
{
    public RailSegment[] segments;

    // Inici de cada tram, calculat a Build().
    Vector3[] startPositions;
    float[] startYaws;        // en graus
    float[] startDistances;
    float totalLength;

    void Awake()
    {
        Build();
    }

    // Recorregut de prova en afegir el component.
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

    // Calcula on comença cada tram.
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

    float GetSegmentLength(int i)
    {
        RailSegment s = segments[i];
        if (s.turnAngle == 0f)
            return s.length;
        return s.radius * Mathf.Abs(s.turnAngle) * Mathf.Deg2Rad;
    }

    int FindSegment(float distance)
    {
        for (int i = segments.Length - 1; i >= 0; i--)
        {
            if (distance >= startDistances[i])
                return i;
        }
        return 0;
    }

    // Posició després d'avançar d metres dins del tram i.
    Vector3 PointInSegment(int i, float d)
    {
        RailSegment s = segments[i];
        Vector3 start = startPositions[i];
        Quaternion startRotation = Quaternion.Euler(0f, startYaws[i], 0f);

        if (s.turnAngle == 0f)
            return start + startRotation * Vector3.forward * d;

        // Corba: girem el punt inicial al voltant del centre del cercle.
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

    // Orientació en un punt. A les corbes va canviant.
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

    // Dibuixa el raïl a la vista Scene.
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
