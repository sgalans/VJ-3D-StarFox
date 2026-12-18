using UnityEngine;

// Cel del nivell i parets de "cel fals" als costats del raïl.
//
// Perquè el jugador no vegi els trams del nivell que encara han de venir, a banda i banda
// del raïl hi ha una paret alta que el segueix per totes les corbes. La paret no té llum
// ni textura: cada píxel pinta el color que tindria el cel en aquella direcció, amb el
// mateix càlcul que el skybox. Així no es nota on és, però tapa tot el que hi ha darrere.
// Mirant endavant en una recta llarga la paret no tapa res, i per això també hi ha boira
// del color de l'horitzó, que fa que el que és lluny es fongui amb el cel.
//
// No cal posar-lo a l'escena: el crea el GameManager en començar. Si es vol canviar algun
// valor des de l'Inspector, es pot afegir a un objecte de l'escena i el GameManager farà
// servir aquell.
public class SkyWalls : MonoBehaviour
{
    [Header("Colors del cel")]
    public Color zenithColor = new Color(0.10f, 0.33f, 0.80f);
    public Color horizonColor = new Color(0.52f, 0.73f, 0.95f);   // també és el color de la boira
    public Color groundColor = new Color(0.52f, 0.73f, 0.95f);    // sota l'horitzó (gairebé no es veu)
    public float gradientExponent = 0.35f;   // com més petit, més aviat es passa al blau de dalt
    public float sunSize = 0.0015f;
    public float sunGlow = 64f;             // com més gran, més petita és l'aurèola del sol
    public float sunIntensity = 1f;

    [Header("Núvols")]
    public Color cloudColor = Color.white;
    public Color cloudShadeColor = new Color(0.72f, 0.78f, 0.88f);  // la part més gruixuda
    [Range(0f, 1f)] public float cloudCover = 0.5f;   // com més gran, menys núvols
    public float cloudSoftness = 0.18f;     // com més gran, més difuminades les vores
    public float cloudScale = 1.2f;         // com més gran, més petits els núvols
    [Range(0f, 1f)] public float cloudOpacity = 0.95f;
    public Vector2 cloudWind = new Vector2(0.01f, 0.004f);  // com es mouen els núvols

    [Header("Parets")]
    public float fromDistance = 0f;         // metres de raïl on comencen
    // On acaben: a l'inici de l'última corba abans del castell. A partir d'aquí ja no calen,
    // la paret es doblegaria sobre ella mateixa.
    public float toDistance = 2987f;
    public float sideDistance = 75f;        // distància al raïl. Ha de ser més petita que el radi de la corba més tancada (100 m)
    public float bottom = -60f;             // alçada de la part de baix respecte del raïl, per sota del terra
    public float top = 150f;                // alçada de la part de dalt respecte del raïl
    public float step = 5f;                 // cada quants metres de raïl hi ha un tall de la paret

    [Header("Boira i càmera")]
    public float fogStart = 200f;           // metres on comença la boira
    public float fogEnd = 420f;             // a partir d'aquí tot és del color de l'horitzó
    public float farClip = 450f;            // la càmera no dibuixa res més lluny

    // El crea el GameManager si no n'hi ha cap a l'escena.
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

        // Els shaders són a Resources perquè s'incloguin a la build encara que cap
        // material de l'escena els faci servir.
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

        // Boira lineal del color de l'horitzó: el que és lluny es fon amb el cel.
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = horizonColor;
        RenderSettings.fogStartDistance = fogStart;
        RenderSettings.fogEndDistance = fogEnd;

        if (Camera.main != null)
            Camera.main.farClipPlane = farClip;
    }

    // El skybox i les parets han de tenir exactament els mateixos valors, si no es veuria la juntura.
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

    // Una sola malla amb les dues parets. Cada step metres de raïl es posen quatre vèrtexs
    // (baix i dalt de la paret esquerra i de la dreta) i s'uneixen amb els del tall anterior.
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

            // Les normals miren cap al raïl, que és des d'on es veuen.
            normals[v] = right;
            normals[v + 1] = right;
            normals[v + 2] = -right;
            normals[v + 3] = -right;

            if (i == 0)
                continue;

            // Dos triangles per a cada paret entre aquest tall i l'anterior.
            int p = v - 4;
            int t = (i - 1) * 12;
            for (int side = 0; side < 2; side++)
            {
                int a = p + side * 2;   // baix del tall anterior
                int b = v + side * 2;   // baix d'aquest tall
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
        // Els vèrtexs ja són en coordenades del món: la malla es queda a l'origen.
        walls.transform.SetParent(transform, true);
        walls.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer meshRenderer = walls.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
        meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
        // Sense col·lisionador: la nau no hi arriba i la mira no s'hi ha d'aturar.
    }
}
