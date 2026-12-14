using UnityEngine;

// Models 3D low-poly del HUD (escut, vida i bomba) que giren una mica endavant i enrere.
// El Canvas del HUD no pot dibuixar models 3D, així que els posem lluny del nivell, en
// una capa pròpia, i una càmera petita els dibuixa en una RenderTexture. El HUD mostra
// cada tros d'aquesta textura en una RawImage, com si fossin icones animades.
// L'escut i la bomba els crea HUDModelBuilder per codi, i la vida és una còpia del cotxe
// del jugador. Si mai es vol canviar algun model, n'hi ha prou de posar-lo a
// Assets/Resources/HUD (shield, life o bomb) i es farà servir aquell.
public class HUDModels : MonoBehaviour
{
    public const int Shield = 0;
    public const int Life = 1;
    public const int Bomb = 2;

    const int hudLayer = 31;             // capa que només veu la càmera del HUD
    const int slotPixels = 128;          // resolució de cada model a la textura
    const float slotWidth = 2f;          // espai que ocupa cada model (unitats del món)
    const float modelSize = 1.4f;        // mida màxima d'un model, perquè no surti del seu tros

    static readonly string[] paths = { "HUD/shield", "HUD/life", "HUD/bomb" };

    // Cap on mira cada model abans de girar. El cotxe mira endavant, com la càmera:
    // el girem perquè es vegi de tres quarts pel davant, com un retrat.
    static readonly float[] baseYaw = { 0f, 150f, 0f };

    public float wobbleAngle = 25f;      // graus que gira cap a cada costat
    public float wobbleSpeed = 1.5f;     // velocitat del vaivé
    public float tilt = 15f;             // inclinació cap endavant, perquè es vegi que és 3D

    Transform[] pivots = new Transform[3];
    RenderTexture texture;

    public RenderTexture Texture { get { return texture; } }

    // Tros de la textura on és el model "index", per a la uvRect de la RawImage.
    public Rect GetSlot(int index)
    {
        return new Rect(index / 3f, 0f, 1f / 3f, 1f);
    }

    GameObject playerModel;              // la nau del jugador, per copiar-ne el model per a la vida

    public static HUDModels Create(GameObject playerModel)
    {
        // Molt per sota del nivell, perquè no es vegi mai amb la càmera principal.
        GameObject root = new GameObject("HUDModels");
        root.transform.position = new Vector3(0f, -5000f, 0f);
        HUDModels models = root.AddComponent<HUDModels>();
        models.playerModel = playerModel;
        models.Build();
        return models;
    }

    void Build()
    {
        texture = new RenderTexture(slotPixels * 3, slotPixels, 16, RenderTextureFormat.ARGB32);
        texture.antiAliasing = 4;
        texture.name = "HUDModels";

        // Càmera ortogràfica que només veu la capa del HUD, amb el fons transparent.
        GameObject cameraObject = new GameObject("HUDCamera");
        cameraObject.transform.SetParent(transform, false);
        cameraObject.transform.localPosition = new Vector3(0f, 0f, -10f);
        Camera hudCamera = cameraObject.AddComponent<Camera>();
        hudCamera.orthographic = true;
        hudCamera.orthographicSize = slotWidth / 2f;
        hudCamera.clearFlags = CameraClearFlags.SolidColor;
        hudCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
        hudCamera.cullingMask = 1 << hudLayer;
        hudCamera.allowHDR = false;
        hudCamera.nearClipPlane = 1f;
        hudCamera.farClipPlane = 20f;
        hudCamera.targetTexture = texture;

        // La càmera principal no ha de veure aquests models.
        if (Camera.main != null)
            Camera.main.cullingMask &= ~(1 << hudLayer);

        for (int i = 0; i < 3; i++)
        {
            GameObject pivot = new GameObject("Pivot" + i);
            pivot.transform.SetParent(transform, false);
            pivot.transform.localPosition = new Vector3((i - 1) * slotWidth, 0f, 0f);
            pivots[i] = pivot.transform;
            AddModel(i, pivot.transform);
        }
    }

    void Update()
    {
        // Cada model va endavant i enrere amb un sinus, una mica desfasat dels altres
        // perquè no es moguin tots alhora.
        for (int i = 0; i < pivots.Length; i++)
        {
            float angle = Mathf.Sin(Time.time * wobbleSpeed + i * 1.3f) * wobbleAngle;
            pivots[i].localRotation = Quaternion.Euler(tilt, baseYaw[i] + angle, 0f);
        }
    }

    void AddModel(int index, Transform pivot)
    {
        GameObject model;
        GameObject prefab = Resources.Load<GameObject>(paths[index]);
        if (prefab != null)
            model = CopyWithoutBehaviour(prefab);
        else if (index == Shield)
            model = HUDModelBuilder.CreateShield();
        else if (index == Bomb)
            model = HUDModelBuilder.CreateBomb();
        else if (playerModel != null)
            model = CopyWithoutBehaviour(playerModel);
        else
            model = CreatePlaceholder(index);

        foreach (Transform t in model.GetComponentsInChildren<Transform>(true))
            t.gameObject.layer = hudLayer;

        // Ajustem la mida i el centre perquè qualsevol model ocupi el mateix espai,
        // sigui quina sigui la seva escala original.
        model.transform.SetParent(pivot, false);
        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;

        Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            return;
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        float biggest = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
        if (biggest <= 0f)
            return;
        float scale = modelSize / biggest;
        model.transform.localScale *= scale;
        model.transform.position -= (bounds.center - pivot.position) * scale;
    }

    // Fa una còpia que només es veu: sense scripts, col·lisionadors ni Rigidbody, perquè
    // la còpia de la nau no es mogui, no dispari i no xoqui amb res. La fem dins d'un pare
    // desactivat i ho traiem tot abans d'activar-la, així els scripts no arriben a engegar-se.
    GameObject CopyWithoutBehaviour(GameObject source)
    {
        GameObject holder = new GameObject("Copy");
        holder.SetActive(false);
        GameObject copy = Instantiate(source, holder.transform);
        copy.SetActive(true);   // per si l'original estava desactivat; el pare encara no ho està

        foreach (MonoBehaviour m in copy.GetComponentsInChildren<MonoBehaviour>(true))
            DestroyImmediate(m);
        foreach (Collider c in copy.GetComponentsInChildren<Collider>(true))
            DestroyImmediate(c);
        foreach (Rigidbody r in copy.GetComponentsInChildren<Rigidbody>(true))
            DestroyImmediate(r);
        foreach (AudioSource a in copy.GetComponentsInChildren<AudioSource>(true))
            DestroyImmediate(a);

        copy.transform.SetParent(null, false);
        copy.transform.localPosition = Vector3.zero;
        copy.transform.localRotation = Quaternion.identity;
        Destroy(holder);
        return copy;
    }

    // Formes senzilles per si no hi ha cap model.
    GameObject CreatePlaceholder(int index)
    {
        GameObject shape;
        Color color;
        if (index == Shield)
        {
            shape = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            shape.transform.localScale = new Vector3(1f, 0.1f, 1.2f);
            shape.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            color = new Color(0.3f, 0.85f, 1f);
        }
        else if (index == Life)
        {
            shape = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            color = new Color(1f, 0.3f, 0.35f);
        }
        else
        {
            shape = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            color = new Color(0.25f, 0.25f, 0.3f);
        }

        // El posem dins d'un pare perquè la rotació de la forma no es perdi en ajustar-la.
        GameObject holder = new GameObject("Placeholder");
        shape.transform.SetParent(holder.transform, false);
        Renderer renderer = shape.GetComponent<Renderer>();
        renderer.material.color = color;
        return holder;
    }

    void OnDestroy()
    {
        if (texture != null)
            texture.Release();
    }
}
