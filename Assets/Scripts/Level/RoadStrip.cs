using System.Collections.Generic;
using UnityEngine;

// Carretera que va per sota del raïl en un tros del nivell: l'asfalt al mig, amb una
// línia discontínua al centre i una de contínua a cada vora, i voreres a banda i banda
// fins a sota dels edificis.
//
// Com les parets de cel (SkyWalls), es fa amb malles que segueixen el raïl: cada step
// metres es posa un tall, i així la carretera també gira a les corbes.
//
// Amb les voreres i les línies apagades serveix també per al camí de terra del bosc.
public class RoadStrip : MonoBehaviour
{
    public RailPath railPath;

    [Header("Tros del raïl")]
    public float fromDistance = 0f;      // on comença la carretera (metres de raïl)
    public float toDistance = 1565f;     // on acaba
    public float step = 4f;              // cada quants metres hi ha un tall de la malla

    [Header("Amplades (des del centre del raïl)")]
    public float roadHalfWidth = 8f;     // mitja amplada de l'asfalt
    public float sidewalkWidth = 40f;    // amplada de cada vorera, que arriba fins a sota dels edificis

    [Header("Parts")]
    public bool drawSidewalks = true;    // apagat, només hi ha el camí del mig (el camí de terra del bosc)
    public bool drawLines = true;        // apagat, no hi ha línies pintades

    [Header("Línies")]
    public float lineWidth = 0.3f;
    public float dashLength = 3f;        // llargada de cada tros de la línia del mig
    public float dashGap = 6f;           // espai entre trossos
    public float edgeLineInset = 0.5f;   // distància de la línia de la vora fins a la vorera

    [Header("Materials")]
    public Material roadMaterial;
    public Material sidewalkMaterial;
    public Material lineMaterial;
    public float roadTile = 4f;          // metres que ocupa una còpia de la textura de l'asfalt
    public float sidewalkTile = 3f;      // i de la vorera

    [Header("Alçades")]
    public float groundHeight = -10f;    // el terra on hi ha els edificis
    public float sidewalkHeight = 0.15f; // la vorera és una mica més alta que l'asfalt

    void Start()
    {
        if (railPath == null)
            railPath = FindAnyObjectByType<RailPath>();
        if (railPath == null)
        {
            Debug.LogWarning("RoadStrip: no hi ha cap RailPath a l'escena");
            return;
        }

        float end = Mathf.Min(toDistance, railPath.GetTotalLength());

        // L'asfalt queda un pèl per sobre del terra perquè no parpellegin l'un amb l'altre.
        float roadY = groundHeight + 0.02f;
        float sidewalkY = roadY + sidewalkHeight;

        CreatePart("Asfalt", roadMaterial,
                   Strip(fromDistance, end, -roadHalfWidth, roadHalfWidth, roadY, roadTile));

        // Voreres: la part de dalt i el costat que dona a l'asfalt (el bordillo).
        if (drawSidewalks)
        {
            CreatePart("Vorera esquerra", sidewalkMaterial, Combine(
                Strip(fromDistance, end, -roadHalfWidth - sidewalkWidth, -roadHalfWidth, sidewalkY, sidewalkTile),
                Curb(fromDistance, end, -roadHalfWidth, roadY, sidewalkY, 1f)));
            CreatePart("Vorera dreta", sidewalkMaterial, Combine(
                Strip(fromDistance, end, roadHalfWidth, roadHalfWidth + sidewalkWidth, sidewalkY, sidewalkTile),
                Curb(fromDistance, end, roadHalfWidth, roadY, sidewalkY, -1f)));
        }

        if (drawLines)
            CreateLines(end, roadY);
    }

    // Línies: una contínua a cada vora i la discontínua del mig.
    void CreateLines(float end, float roadY)
    {
        float lineY = roadY + 0.01f;
        float edge = roadHalfWidth - edgeLineInset;
        List<Mesh> lines = new List<Mesh>();
        lines.Add(Strip(fromDistance, end, -edge - lineWidth, -edge, lineY, 1f));
        lines.Add(Strip(fromDistance, end, edge, edge + lineWidth, lineY, 1f));
        for (float d = fromDistance; d + dashLength <= end; d += dashLength + dashGap)
            lines.Add(Strip(d, d + dashLength, -lineWidth / 2f, lineWidth / 2f, lineY, 1f));
        CreatePart("Línies", lineMaterial, Combine(lines.ToArray()));
    }

    // Crea un objecte fill amb la malla i el material.
    void CreatePart(string name, Material material, Mesh mesh)
    {
        GameObject part = new GameObject(name);
        part.transform.SetParent(transform, false);
        part.transform.position = Vector3.zero;
        part.transform.rotation = Quaternion.identity;
        part.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer meshRenderer = part.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
    }

    // Tira plana horitzontal que segueix el raïl entre les distàncies from i to, i va
    // de la distància lateral left a right (negatiu és a l'esquerra del raïl).
    // Les UV són en metres dividits per tile, així la textura es repeteix sense estirar-se.
    Mesh Strip(float from, float to, float left, float right, float y, float tile)
    {
        int slices = Mathf.Max(2, Mathf.CeilToInt((to - from) / step) + 1);
        Vector3[] vertices = new Vector3[slices * 2];
        Vector2[] uvs = new Vector2[slices * 2];
        int[] triangles = new int[(slices - 1) * 6];

        for (int i = 0; i < slices; i++)
        {
            float d = Mathf.Min(from + i * step, to);
            Vector3 position = railPath.GetPosition(d);
            Vector3 side = railPath.GetRotation(d) * Vector3.right;
            position.y = y;

            vertices[i * 2] = position + side * left;
            vertices[i * 2 + 1] = position + side * right;
            uvs[i * 2] = new Vector2(left / tile, d / tile);
            uvs[i * 2 + 1] = new Vector2(right / tile, d / tile);

            if (i > 0)
            {
                // Dos triangles entre aquest tall i l'anterior, mirant amunt.
                int t = (i - 1) * 6;
                int a = (i - 1) * 2;
                int b = i * 2;
                triangles[t] = a;
                triangles[t + 1] = b;
                triangles[t + 2] = a + 1;
                triangles[t + 3] = a + 1;
                triangles[t + 4] = b;
                triangles[t + 5] = b + 1;
            }
        }
        return Finish(vertices, uvs, triangles);
    }

    // Costat vertical de la vorera, a la distància lateral offset, entre bottom i top.
    // facing diu cap a on mira: 1 cap a la dreta del raïl, -1 cap a l'esquerra.
    Mesh Curb(float from, float to, float offset, float bottom, float top, float facing)
    {
        int slices = Mathf.Max(2, Mathf.CeilToInt((to - from) / step) + 1);
        Vector3[] vertices = new Vector3[slices * 2];
        Vector2[] uvs = new Vector2[slices * 2];
        int[] triangles = new int[(slices - 1) * 6];

        for (int i = 0; i < slices; i++)
        {
            float d = Mathf.Min(from + i * step, to);
            Vector3 position = railPath.GetPosition(d) + railPath.GetRotation(d) * Vector3.right * offset;
            vertices[i * 2] = new Vector3(position.x, bottom, position.z);
            vertices[i * 2 + 1] = new Vector3(position.x, top, position.z);
            uvs[i * 2] = new Vector2(0f, d / sidewalkTile);
            uvs[i * 2 + 1] = new Vector2((top - bottom) / sidewalkTile, d / sidewalkTile);

            if (i > 0)
            {
                int t = (i - 1) * 6;
                int a = (i - 1) * 2;
                int b = i * 2;
                // L'ordre dels vèrtexs decideix cap a on mira la cara.
                if (facing > 0f)
                {
                    triangles[t] = a; triangles[t + 1] = a + 1; triangles[t + 2] = b;
                    triangles[t + 3] = b; triangles[t + 4] = a + 1; triangles[t + 5] = b + 1;
                }
                else
                {
                    triangles[t] = a; triangles[t + 1] = b; triangles[t + 2] = a + 1;
                    triangles[t + 3] = a + 1; triangles[t + 4] = b; triangles[t + 5] = b + 1;
                }
            }
        }
        return Finish(vertices, uvs, triangles);
    }

    Mesh Finish(Vector3[] vertices, Vector2[] uvs, int[] triangles)
    {
        Mesh mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();   // el mapa de normals de la textura les necessita
        mesh.RecalculateBounds();
        return mesh;
    }

    // Ajunta diverses malles en una sola, per dibuixar-les totes de cop.
    Mesh Combine(params Mesh[] meshes)
    {
        CombineInstance[] parts = new CombineInstance[meshes.Length];
        for (int i = 0; i < meshes.Length; i++)
        {
            parts[i].mesh = meshes[i];
            parts[i].transform = Matrix4x4.identity;
        }
        Mesh combined = new Mesh();
        combined.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        combined.CombineMeshes(parts, true, true);
        for (int i = 0; i < meshes.Length; i++)
            Destroy(meshes[i]);
        return combined;
    }
}
