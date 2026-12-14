using System.Collections.Generic;
using UnityEngine;

// Crea per codi els models low-poly de l'escut i de la bomba del HUD, amb el mateix estil
// que el cotxe del jugador: pocs polígons, ombrejat pla, colors plans i les parts màgiques
// amb emissió. Els colors són els dels materials del cotxe (Body_Blue, Trim_White, Rune_Glow...).
// La vida no es crea aquí: és una còpia del cotxe del jugador (ho fa HUDModels).
public static class HUDModelBuilder
{
    // Colors dels materials del cotxe, perquè tot el joc faci joc.
    static readonly Color bodyBlue = new Color(0.258f, 0.667f, 0.961f);
    static readonly Color trimWhite = new Color(0.955f, 0.955f, 0.955f);
    static readonly Color runeBase = new Color(0.584f, 0.955f, 1f);
    static readonly Color runeGlow = new Color(0.3f, 0.9f, 1f) * 3f;
    static readonly Color wood = new Color(0.45f, 0.28f, 0.15f);
    static readonly Color bombDark = new Color(0.13f, 0.12f, 0.2f);
    static readonly Color sparkBase = new Color(1f, 0.6f, 0.2f);
    static readonly Color sparkGlow = new Color(1f, 0.5f, 0.1f) * 4f;   // taronja, com la bomba que es dispara

    // Escut tipus heràldic: una placa blava una mica bombada, amb una vora blanca
    // al darrere i una gemma de runa brillant al mig.
    public static GameObject CreateShield()
    {
        GameObject root = new GameObject("ShieldModel");

        Vector2[] outline =
        {
            new Vector2(-0.5f, 0.6f), new Vector2(0f, 0.68f), new Vector2(0.5f, 0.6f),
            new Vector2(0.52f, 0.1f), new Vector2(0.32f, -0.38f), new Vector2(0f, -0.68f),
            new Vector2(-0.32f, -0.38f), new Vector2(-0.52f, 0.1f),
        };

        // Vora blanca: la mateixa forma una mica més gran i al darrere de la placa.
        AddPart(root, "Rim", Plate(Scale(outline, 1.12f), 0.04f, 0.12f, 0.02f), Material(trimWhite, 0.6f));
        // Placa blava, bombada cap endavant (cap a la càmera, que mira cap a +Z).
        AddPart(root, "Plate", Plate(outline, -0.02f, 0.06f, 0.16f), Material(bodyBlue, 0.65f));

        // Gemma de runa: un octàedre allargat que brilla, sortint de la placa.
        GameObject gem = AddPart(root, "Rune", Octahedron(0.16f, 0.24f, 0.1f), Material(runeBase, 0.5f, runeGlow));
        gem.transform.localPosition = new Vector3(0f, 0.05f, -0.2f);

        return root;
    }

    // Bomba màgica: una esfera fosca de pocs polígons amb una franja de runa brillant,
    // un tap blanc, una metxa de fusta i una espurna taronja.
    public static GameObject CreateBomb()
    {
        GameObject root = new GameObject("BombModel");

        AddPart(root, "Body", Icosphere(0.5f), Material(bombDark, 0.4f));

        // Franja brillant a l'equador, una mica inclinada perquè es vegi de cara.
        GameObject band = AddPart(root, "RuneBand", Ring(0.51f, 0.05f, 10, 4), Material(runeBase, 0.5f, runeGlow));
        band.transform.localRotation = Quaternion.Euler(-20f, 0f, 10f);

        GameObject cap = AddPart(root, "Cap", Cylinder(0.14f, 0.12f, 6), Material(trimWhite, 0.6f));
        cap.transform.localPosition = new Vector3(0f, 0.44f, 0f);

        GameObject fuse = AddPart(root, "Fuse", Cylinder(0.035f, 0.18f, 5), Material(wood, 0.2f));
        fuse.transform.localPosition = new Vector3(0.02f, 0.55f, 0f);
        fuse.transform.localRotation = Quaternion.Euler(0f, 0f, -20f);

        GameObject spark = AddPart(root, "Spark", Octahedron(0.08f, 0.1f, 0.08f), Material(sparkBase, 0.5f, sparkGlow));
        spark.transform.localPosition = new Vector3(0.08f, 0.72f, 0f);

        return root;
    }

    // --- Materials ---

    static Material Material(Color color, float smoothness)
    {
        return Material(color, smoothness, Color.black);
    }

    // Material Lit de l'URP, el mateix shader que fan servir els models del joc.
    static Material Material(Color color, float smoothness, Color emission)
    {
        Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", smoothness);
        material.SetFloat("_Metallic", 0f);
        if (emission.maxColorComponent > 0f)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission);
        }
        return material;
    }

    static GameObject AddPart(GameObject root, string name, Mesh mesh, Material material)
    {
        GameObject part = new GameObject(name);
        part.transform.SetParent(root.transform, false);
        part.AddComponent<MeshFilter>().sharedMesh = mesh;
        part.AddComponent<MeshRenderer>().sharedMaterial = material;
        return part;
    }

    // --- Malles ---
    // Totes fan servir vèrtexs separats per a cada triangle, perquè RecalculateNormals
    // doni una normal per cara i es vegi l'ombrejat pla del low-poly.

    // Va guardant triangles. Cada triangle es gira, si cal, perquè miri cap a "outward",
    // així no cal pensar en l'ordre dels vèrtexs a cada forma.
    class MeshBuilder
    {
        readonly List<Vector3> vertices = new List<Vector3>();

        public void Triangle(Vector3 a, Vector3 b, Vector3 c, Vector3 outward)
        {
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), outward) < 0f)
            {
                Vector3 temp = b;
                b = c;
                c = temp;
            }
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
        }

        // Triangle d'una forma convexa centrada a "center": mira cap enfora.
        public void Outward(Vector3 a, Vector3 b, Vector3 c, Vector3 center)
        {
            Triangle(a, b, c, (a + b + c) / 3f - center);
        }

        public Mesh Build()
        {
            Mesh mesh = new Mesh();
            int[] indices = new int[vertices.Count];
            for (int i = 0; i < indices.Length; i++)
                indices[i] = i;
            mesh.SetVertices(vertices);
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }

    static Vector2[] Scale(Vector2[] points, float factor)
    {
        Vector2[] result = new Vector2[points.Length];
        for (int i = 0; i < points.Length; i++)
            result[i] = points[i] * factor;
        return result;
    }

    // Placa amb el contorn donat: cara del darrere plana a "back", cara del davant a "front"
    // (la Z negativa mira a la càmera) i un vèrtex central encara més endavant ("bulge"),
    // que fa que el davant quedi bombat en facetes.
    static Mesh Plate(Vector2[] outline, float front, float back, float bulge)
    {
        MeshBuilder builder = new MeshBuilder();
        Vector3 frontCenter = new Vector3(0f, 0f, front - bulge);
        Vector3 backCenter = new Vector3(0f, 0f, back);
        Vector3 toCamera = Vector3.back;

        for (int i = 0; i < outline.Length; i++)
        {
            Vector2 p = outline[i];
            Vector2 q = outline[(i + 1) % outline.Length];
            Vector3 pf = new Vector3(p.x, p.y, front);
            Vector3 qf = new Vector3(q.x, q.y, front);
            Vector3 pb = new Vector3(p.x, p.y, back);
            Vector3 qb = new Vector3(q.x, q.y, back);

            builder.Triangle(frontCenter, pf, qf, toCamera);
            builder.Triangle(backCenter, pb, qb, -toCamera);

            // Costat: cap enfora del contorn.
            Vector3 side = new Vector3((p.x + q.x) / 2f, (p.y + q.y) / 2f, 0f);
            builder.Triangle(pf, qf, qb, side);
            builder.Triangle(pf, qb, pb, side);
        }
        return builder.Build();
    }

    // Dos piràmides unides per la base: amplada, alçada i gruix.
    static Mesh Octahedron(float width, float height, float depth)
    {
        Vector3[] points =
        {
            new Vector3(width, 0f, 0f), new Vector3(-width, 0f, 0f),
            new Vector3(0f, height, 0f), new Vector3(0f, -height, 0f),
            new Vector3(0f, 0f, depth), new Vector3(0f, 0f, -depth),
        };
        MeshBuilder builder = new MeshBuilder();
        int[] xs = { 0, 1 }, ys = { 2, 3 }, zs = { 4, 5 };
        foreach (int x in xs)
            foreach (int y in ys)
                foreach (int z in zs)
                    builder.Outward(points[x], points[y], points[z], Vector3.zero);
        return builder.Build();
    }

    // Esfera feta d'un icosàedre subdividit un cop: 80 cares, prou rodona però amb facetes.
    static Mesh Icosphere(float radius)
    {
        float t = (1f + Mathf.Sqrt(5f)) / 2f;
        Vector3[] v =
        {
            new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0),
            new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t),
            new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1),
        };
        int[] faces =
        {
            0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11,
            1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
            3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9,
            4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1,
        };

        MeshBuilder builder = new MeshBuilder();
        for (int i = 0; i < faces.Length; i += 3)
        {
            Vector3 a = v[faces[i]].normalized * radius;
            Vector3 b = v[faces[i + 1]].normalized * radius;
            Vector3 c = v[faces[i + 2]].normalized * radius;
            // Cada triangle es parteix en quatre, amb els punts del mig portats a l'esfera.
            Vector3 ab = ((a + b) / 2f).normalized * radius;
            Vector3 bc = ((b + c) / 2f).normalized * radius;
            Vector3 ca = ((c + a) / 2f).normalized * radius;
            builder.Outward(a, ab, ca, Vector3.zero);
            builder.Outward(b, bc, ab, Vector3.zero);
            builder.Outward(c, ca, bc, Vector3.zero);
            builder.Outward(ab, bc, ca, Vector3.zero);
        }
        return builder.Build();
    }

    // Cilindre vertical de pocs costats, amb la base a l'origen.
    static Mesh Cylinder(float radius, float height, int sides)
    {
        MeshBuilder builder = new MeshBuilder();
        Vector3 bottom = Vector3.zero;
        Vector3 top = new Vector3(0f, height, 0f);
        for (int i = 0; i < sides; i++)
        {
            float a0 = i * Mathf.PI * 2f / sides;
            float a1 = (i + 1) * Mathf.PI * 2f / sides;
            Vector3 p0 = new Vector3(Mathf.Cos(a0) * radius, 0f, Mathf.Sin(a0) * radius);
            Vector3 p1 = new Vector3(Mathf.Cos(a1) * radius, 0f, Mathf.Sin(a1) * radius);
            Vector3 side = (p0 + p1) / 2f;

            builder.Triangle(p0, p1, p1 + top, side);
            builder.Triangle(p0, p1 + top, p0 + top, side);
            builder.Triangle(bottom, p0, p1, Vector3.down);
            builder.Triangle(top, p0 + top, p1 + top, Vector3.up);
        }
        return builder.Build();
    }

    // Anell (tor) horitzontal de pocs segments: "radius" és el radi de l'anell i
    // "thickness" el del tub.
    static Mesh Ring(float radius, float thickness, int segments, int tubeSides)
    {
        MeshBuilder builder = new MeshBuilder();
        for (int i = 0; i < segments; i++)
        {
            for (int j = 0; j < tubeSides; j++)
            {
                Vector3 a = RingPoint(radius, thickness, segments, tubeSides, i, j);
                Vector3 b = RingPoint(radius, thickness, segments, tubeSides, i + 1, j);
                Vector3 c = RingPoint(radius, thickness, segments, tubeSides, i + 1, j + 1);
                Vector3 d = RingPoint(radius, thickness, segments, tubeSides, i, j + 1);

                // Cap enfora del tub: des del centre del tub en aquest tros.
                float mid = (i + 0.5f) * Mathf.PI * 2f / segments;
                Vector3 tubeCenter = new Vector3(Mathf.Cos(mid), 0f, Mathf.Sin(mid)) * radius;
                Vector3 quadCenter = (a + b + c + d) / 4f;
                builder.Triangle(a, b, c, quadCenter - tubeCenter);
                builder.Triangle(a, c, d, quadCenter - tubeCenter);
            }
        }
        return builder.Build();
    }

    static Vector3 RingPoint(float radius, float thickness, int segments, int tubeSides, int i, int j)
    {
        float around = i * Mathf.PI * 2f / segments;
        float tube = j * Mathf.PI * 2f / tubeSides;
        Vector3 direction = new Vector3(Mathf.Cos(around), 0f, Mathf.Sin(around));
        return direction * (radius + Mathf.Cos(tube) * thickness) + Vector3.up * Mathf.Sin(tube) * thickness;
    }
}
