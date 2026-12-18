using UnityEngine;

// Cel del nivell i parets de cel fals als costats del raïl.
// Les parets tapen els trams que encara han de venir. Es pinten amb el mateix
// color que el cel en aquella direcció, i així no es nota on són.
// La boira fa que el que és lluny es fongui amb el cel.
// El crea el GameManager en començar.
public class SkyWalls : MonoBehaviour
{
    [Header("Colors del cel")]
    public Color zenithColor = new Color(0.10f, 0.33f, 0.80f);
    public Color horizonColor = new Color(0.52f, 0.73f, 0.95f);   // també és el color de la boira
    public Color groundColor = new Color(0.52f, 0.73f, 0.95f);
    public float gradientExponent = 0.35f;
    public float sunSize = 0.0015f;
    public float sunGlow = 64f;
    public float sunIntensity = 1f;

    [Header("Núvols")]
    public Color cloudColor = Color.white;
    public Color cloudShadeColor = new Color(0.72f, 0.78f, 0.88f);
    [Range(0f, 1f)] public float cloudCover = 0.5f;
    public float cloudSoftness = 0.18f;
    public float cloudScale = 1.2f;
    [Range(0f, 1f)] public float cloudOpacity = 0.95f;
    public Vector2 cloudWind = new Vector2(0.01f, 0.004f);

    [Header("Parets")]
    public float fromDistance = 0f;
    // Acaben abans de l'última corba del bosc, si no la paret es doblegaria.
    public float toDistance = 2987f;
    public float sideDistance = 75f;        // ha de ser més petit que el radi de la corba més tancada
    public float bottom = -60f;
    public float top = 150f;
    public float step = 5f;

    [Header("Boira i càmera")]
    public float fogStart = 200f;
    public float fogEnd = 420f;
    public float farClip = 450f;

    public static SkyWalls Create()
    {
        SkyWalls existing = FindAnyObjectByType<SkyWalls>();
        if (existing != null)
            return existing;
        return new GameObject("SkyWalls").AddComponent<SkyWalls>();
    }

    void Start()
    {
        RailPath path = FindAnyObjectByType<RailPath>();
        if (path == null)
        {
            Debug.LogWarning("SkyWalls: no hi ha cap RailPath a l'escena");
            return;
        }

        // Els shaders són a Resources perquè s'incloguin a la build.
        Shader skyboxShader = Resources.Load<Shader>("Sky/SkyboxGradient");
        Shader wallShader = Resources.Load<Shader>("Sky/SkyWall");
        if (skyboxShader == null || wallShader == null)
        {
            Debug.LogWarning("SkyWalls: no es troben els shaders de Resources/Sky");
            return;
        }

        Material skyboxMaterial = new Material(skyboxShader);
        SetColors(skyboxMaterial);
        RenderSettings.skybox = skyboxMaterial;

        Material wallMaterial = new Material(wallShader);
        SetColors(wallMaterial);
        CreateWalls(path, wallMaterial);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = horizonColor;
        RenderSettings.fogStartDistance = fogStart;
        RenderSettings.fogEndDistance = fogEnd;

        if (Camera.main != null)
            Camera.main.farClipPlane = farClip;
    }

    // El skybox i les parets han de tenir els mateixos valors.
    void SetColors(Material material)
    {
        material.SetColor("_ZenithColor", zenithColor);
        material.SetColor("_HorizonColor", horizonColor);
        material.SetColor("_GroundColor", groundColor);
        material.SetFloat("_Exponent", gradientExponent);
        material.SetFloat("_SunSize", sunSize);
        material.SetFloat("_SunGlow", sunGlow);
        material.SetFloat("_SunIntensity", sunIntensity);
        material.SetColor("_CloudColor", cloudColor);
        material.SetColor("_CloudShadeColor", cloudShadeColor);
        material.SetFloat("_CloudCover", cloudCover);
        material.SetFloat("_CloudSoftness", cloudSoftness);
        material.SetFloat("_CloudScale", cloudScale);
        material.SetFloat("_CloudOpacity", cloudOpacity);
        material.SetVector("_CloudWind", cloudWind);
    }

    // Una sola malla per a les dues parets. Cada step metres es posen quatre vèrtexs.
    void CreateWalls(RailPath path, Material material)
    {
        float end = Mathf.Min(toDistance, path.GetTotalLength());
        int slices = Mathf.Max(2, Mathf.CeilToInt((end - fromDistance) / step) + 1);

        Vector3[] vertices = new Vector3[slices * 4];
        Vector3[] normals = new Vector3[slices * 4];
        int[] triangles = new int[(slices - 1) * 12];

        for (int i = 0; i < slices; i++)
        {
            float distance = Mathf.Min(fromDistance + i * step, end);
            Vector3 position = path.GetPosition(distance);
            Vector3 right = path.GetRotation(distance) * Vector3.right;

            Vector3 left = position - right * sideDistance;
            Vector3 rightSide = position + right * sideDistance;

            int v = i * 4;
            vertices[v] = left + Vector3.up * bottom;
            vertices[v + 1] = left + Vector3.up * top;
            vertices[v + 2] = rightSide + Vector3.up * bottom;
            vertices[v + 3] = rightSide + Vector3.up * top;

            normals[v] = right;
            normals[v + 1] = right;
            normals[v + 2] = -right;
            normals[v + 3] = -right;

            if (i == 0)
                continue;

            int p = v - 4;
            int t = (i - 1) * 12;
            for (int side = 0; side < 2; side++)
            {
                int a = p + side * 2;
                int b = v + side * 2;
                triangles[t++] = a;
                triangles[t++] = a + 1;
                triangles[t++] = b;
                triangles[t++] = b;
                triangles[t++] = a + 1;
                triangles[t++] = b + 1;
            }
        }

        Mesh mesh = new Mesh();
        mesh.name = "SkyWalls";
        if (vertices.Length > 65000)
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();

        GameObject walls = new GameObject("SkyWallsMesh");
        walls.transform.SetParent(transform, true);
        walls.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer meshRenderer = walls.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
        meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
        // Sense col·lisionador.
    }
}
