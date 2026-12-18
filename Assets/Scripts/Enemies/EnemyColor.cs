using UnityEngine;

// Pinta d'un color la capa (i el barret, si en té) del model d'un enemic, perquè
// cada tipus es distingeixi d'un cop d'ull: blau el mag volador, vermell el mag dret
// i groc el de ziga-zaga. Els materials venen dins del FBX i els comparteixen
// els tres models, per això no els canviem: fem servir un MaterialPropertyBlock,
// que només afecta aquest objecte.
public class EnemyColor : MonoBehaviour
{
    public Color color = new Color(0.55f, 0.75f, 1f);
    public string[] parts = { "Cloak", "Hat" };   // els materials que comencen així es pinten

    void Start()
    {
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        for (int r = 0; r < renderers.Length; r++)
        {
            Material[] materials = renderers[r].sharedMaterials;
            for (int m = 0; m < materials.Length; m++)
            {
                if (materials[m] == null || !IsPart(materials[m].name))
                    continue;

                // Cada material del model té el seu bloc (l'índex m), així només
                // canvia la capa i no les botes ni l'escombra.
                renderers[r].GetPropertyBlock(block, m);
                block.SetColor("_BaseColor", color);
                renderers[r].SetPropertyBlock(block, m);
            }
        }
    }

    bool IsPart(string materialName)
    {
        for (int i = 0; i < parts.Length; i++)
        {
            if (materialName.StartsWith(parts[i]))
                return true;
        }
        return false;
    }
}
