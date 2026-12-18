using UnityEngine;

// Models 3D del HUD (escut, vida i bomba) que giren endavant i enrere.
// El Canvas no pot dibuixar models 3D, per això una càmera els dibuixa en una
// RenderTexture i el HUD la mostra amb RawImages.
// Els prefabs són a Assets/Resources/HUD.
public class HUDModels : MonoBehaviour
{
    public const int Shield = 0;
    public const int Life = 1;
    public const int Bomb = 2;

    const int hudLayer = 31;             // capa que només veu la càmera del HUD
    const int slotPixels = 128;
    const float slotWidth = 2f;
    const float modelSize = 1.4f;

    static readonly string[] paths = { "HUD/shield", "HUD/life", "HUD/bomb" };

    // Cap on mira cada model. El cotxe es veu de tres quarts.
    static readonly float[] baseYaw = { 0f, 150f, 0f };

    public float wobbleAngle = 25f;
    public float wobbleSpeed = 1.5f;
    public float tilt = 15f;

    Transform[] pivots = new Transform[3];
    RenderTexture texture;

    public RenderTexture Texture { get { return texture; } }

    // Tros de la textura on és el model index.
    public Rect GetSlot(int index)
    {
        return new Rect(index / 3f, 0f, 1f / 3f, 1f);
    }

    public static HUDModels Create()
    {
        // Lluny del nivell perquè no es vegin.
        GameObject root = new GameObject("HUDModels");
        root.transform.position = new Vector3(0f, -5000f, 0f);
        HUDModels models = root.AddComponent<HUDModels>();
        models.Build();
        return models;
    }

    void Build()
    {
        texture = new RenderTexture(slotPixels * 3, slotPixels, 16, RenderTextureFormat.ARGB32);
        texture.antiAliasing = 4;
        texture.name = "HUDModels";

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
        // Cada model una mica desfasat perquè no es moguin tots alhora.
        for (int i = 0; i < pivots.Length; i++)
        {
            float angle = Mathf.Sin(Time.time * wobbleSpeed + i * 1.3f) * wobbleAngle;
            pivots[i].localRotation = Quaternion.Euler(tilt, baseYaw[i] + angle, 0f);
        }
    }

    void AddModel(int index, Transform pivot)
    {
        GameObject prefab = Resources.Load<GameObject>(paths[index]);
        if (prefab == null)
        {
            Debug.LogWarning("HUD: no s'ha trobat el model Resources/" + paths[index]);
            return;
        }

        GameObject model = Instantiate(prefab);

        foreach (Transform t in model.GetComponentsInChildren<Transform>(true))
            t.gameObject.layer = hudLayer;

        // Ajustem la mida perquè tots ocupin el mateix espai.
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

    void OnDestroy()
    {
        if (texture != null)
            texture.Release();
    }
}
