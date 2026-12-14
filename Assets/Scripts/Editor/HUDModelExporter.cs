using System.IO;
using UnityEditor;
using UnityEngine;

// Opció de menú de l'editor (Tools > HUD > Crear models del HUD) que guarda els models del HUD
// com a fitxers del projecte, a Assets/Resources/HUD: les malles, els materials i un prefab
// per a cada model (shield, life i bomb). Fa servir el mateix codi que HUDModelBuilder.
// Un cop creats, el HUD carrega aquests prefabs en lloc de fer els models en començar la partida,
// i es poden obrir i retocar a l'editor com qualsevol altre model.
public static class HUDModelExporter
{
    const string folder = "Assets/Resources/HUD";
    const string meshFolder = folder + "/Meshes";
    const string materialFolder = folder + "/Materials";
    const string carModel = "Assets/Models/MagicCar/CotxeVolador.fbx";

    [MenuItem("Tools/HUD/Crear models del HUD")]
    static void Export()
    {
        Directory.CreateDirectory(meshFolder);
        Directory.CreateDirectory(materialFolder);
        AssetDatabase.Refresh();

        SaveModel(HUDModelBuilder.CreateShield(), "shield");
        SaveModel(HUDModelBuilder.CreateBomb(), "bomb");
        SaveCar("life");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<Object>(folder + "/shield.prefab");
        Debug.Log("HUD: models guardats a " + folder);
    }

    // Guarda la malla i el material de cada part com a fitxers, i després el model sencer com a prefab.
    static void SaveModel(GameObject model, string name)
    {
        foreach (MeshFilter filter in model.GetComponentsInChildren<MeshFilter>())
        {
            string partName = name + "_" + filter.gameObject.name;

            Mesh mesh = filter.sharedMesh;
            mesh.name = partName;
            filter.sharedMesh = Replace(mesh, meshFolder + "/" + partName + ".asset");

            MeshRenderer renderer = filter.GetComponent<MeshRenderer>();
            Material material = renderer.sharedMaterial;
            material.name = partName;
            renderer.sharedMaterial = Replace(material, materialFolder + "/" + partName + ".mat");
        }

        PrefabUtility.SaveAsPrefabAsset(model, folder + "/" + name + ".prefab");
        Object.DestroyImmediate(model);
    }

    // La vida és el mateix cotxe del jugador: el prefab només conté el model del cotxe,
    // així si algun dia es canvia el cotxe, la icona canvia amb ell.
    static void SaveCar(string name)
    {
        GameObject car = AssetDatabase.LoadAssetAtPath<GameObject>(carModel);
        if (car == null)
        {
            Debug.LogWarning("HUD: no s'ha trobat " + carModel + ", la vida continuarà copiant la nau en començar la partida");
            return;
        }

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(car);
        PrefabUtility.SaveAsPrefabAsset(instance, folder + "/" + name + ".prefab");
        Object.DestroyImmediate(instance);
    }

    // Si el fitxer ja existeix (perquè s'ha tornat a fer servir l'opció), l'esborrem i el tornem a crear.
    static T Replace<T>(T asset, string path) where T : Object
    {
        if (AssetDatabase.LoadAssetAtPath<Object>(path) != null)
            AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }
}
