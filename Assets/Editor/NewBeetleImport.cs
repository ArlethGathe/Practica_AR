using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

internal static class NewBeetleImport
{
    internal const string PrefabPath = "Assets/Departamento/Prefabs/Volkswagen_NewBeetle_Pink.prefab";
    private const string FbxPath = "Assets/Departamento/Models/Volkswagen_NewBeetle_Pink.fbx";
    private const string ScenePath = "Assets/Scenes/Departamento.unity";
    private const string MaterialFolder = "Assets/Departamento/Materials/NewBeetle";

    [MenuItem("Departamento/Importar New Beetle desde FBX")]
    private static void ImportAndReplace()
    {
        var importer = (ModelImporter)AssetImporter.GetAtPath(FbxPath);
        if (importer == null) throw new InvalidOperationException("Falta el FBX del New Beetle.");
        if (importer.importNormals != ModelImporterNormals.Import ||
            importer.importCameras || importer.importLights || importer.importAnimation)
        {
            importer.importNormals = ModelImporterNormals.Import;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importAnimation = false;
            importer.SaveAndReimport();
        }

        var model = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        Directory.CreateDirectory(MaterialFolder);
        Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
        AssetDatabase.Refresh();

        var staging = new GameObject("Volkswagen New Beetle rosa");
        try
        {
            var car = (GameObject)PrefabUtility.InstantiatePrefab(model);
            car.transform.SetParent(staging.transform,false);
            var renderers = car.GetComponentsInChildren<MeshRenderer>();
            if (renderers.Length < 60) throw new InvalidOperationException("El FBX no contiene suficientes piezas.");
            var materials = Materials();
            foreach (var renderer in renderers)
            {
                renderer.sharedMaterials = renderer.sharedMaterials.Select(material =>
                {
                    if (material == null || !materials.TryGetValue(material.name,out var replacement))
                        throw new InvalidOperationException($"Material desconocido {material?.name} en {renderer.name}.");
                    return replacement;
                }).ToArray();
                var mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
                if (mesh == null || !mesh.HasVertexAttribute(VertexAttribute.Normal) ||
                    !mesh.HasVertexAttribute(VertexAttribute.TexCoord0))
                    throw new InvalidOperationException("Faltan normales o UV de "+renderer.name);
            }

            var front = renderers.First(r => r.name.Replace('_',' ').StartsWith("Cristal faro",StringComparison.Ordinal));
            var rear = renderers.First(r => r.name.Replace('_',' ').StartsWith("Cristal rojo calavera",StringComparison.Ordinal));
            Vector3 forward = rear.bounds.center-front.bounds.center;
            var horizontal = new Vector3(forward.x,0,forward.z).normalized;
            car.transform.rotation = Quaternion.FromToRotation(horizontal,Vector3.forward) * car.transform.rotation;
            var bounds = GetBounds(renderers);
            if (bounds.size.z < 4.05f || bounds.size.z > 4.24f ||
                bounds.size.x < 1.7f || bounds.size.x > 2.05f ||
                bounds.size.y < 1.50f || bounds.size.y > 1.65f)
                throw new InvalidOperationException("Dimensiones del FBX fuera de escala: "+bounds.size);
            car.transform.position -= new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
            if (PrefabUtility.SaveAsPrefabAsset(staging,PrefabPath)==null)
                throw new InvalidOperationException("Unity no pudo guardar el prefab.");
        }
        finally { UnityEngine.Object.DestroyImmediate(staging); }

        var scene = EditorSceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            scene = EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);

        var garage = scene.GetRootGameObjects().Single(root => root.name == "07 Cochera");
        var old = garage.transform.Find("Volkswagen New Beetle rosa");
        if (old == null) throw new InvalidOperationException("No se encontró el automóvil anterior.");
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        var replacement = (GameObject)PrefabUtility.InstantiatePrefab(prefab,garage.transform);
        replacement.name = old.name;
        replacement.transform.SetPositionAndRotation(old.position,old.rotation);
        replacement.transform.SetSiblingIndex(old.GetSiblingIndex());
        var finalBounds = GetBounds(replacement.GetComponentsInChildren<MeshRenderer>());
        if (finalBounds.min.x < 10.21f || finalBounds.max.x > 13.87f || finalBounds.min.z < 0 ||
            finalBounds.max.z > 5.57f || finalBounds.min.y < -.004f)
        {
            UnityEngine.Object.DestroyImmediate(replacement);
            throw new InvalidOperationException("El automóvil importado queda fuera de la plaza: "+finalBounds);
        }
        UnityEngine.Object.DestroyImmediate(old.gameObject);
        Selection.activeGameObject = replacement;
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("No se pudo guardar Departamento.");
        AssetDatabase.SaveAssets();
        Debug.Log("New Beetle importado desde Autodesk FBX. Dimensiones "+finalBounds.size+" m.");
    }

    private static Bounds GetBounds(MeshRenderer[] renderers)
    {
        var bounds=renderers[0].bounds;
        foreach (var renderer in renderers.Skip(1))
            bounds.Encapsulate(renderer.bounds);
        return bounds;
    }

    private static Dictionary<string,Material> Materials() => new()
    {
        ["Pintura_Rosa_Pastel"] = Material("Pintura Rosa Pastel","D9A6B4",.74f,.09f),
        ["Cristal_Polarizado"] = Material("Cristal Polarizado","526B73",.84f,0,.53f),
        ["Cristal_Faros"] = Material("Cristal Faros","DDEDF6",.93f,0,.25f),
        ["Policarbonato_Rojo"] = Material("Calaveras Rojas","A51B2D",.78f,0,.71f),
        ["Reflector_Rojo"] = Material("Reflector Rojo","72101D",.55f,.14f),
        ["Caucho_Negro"] = Material("Caucho Negro","1D1C20",.16f,0),
        ["Surcos_Caucho"] = Material("Surcos Caucho","101015",.12f,0),
        ["ABS_Molduras"] = Material("ABS Molduras","232226",.35f,0),
        ["Acero_Reflejos"] = Material("Acero Reflejos","9DA8AE",.70f,.69f),
        ["Aluminio_Rines"] = Material("Aluminio Rines","C7CED6",.66f,.67f),
        ["Cromo_Emblemas"] = Material("Cromo Emblemas","D5DFE8",.90f,.92f),
        ["Interior_Antracita"] = Material("Interior Antracita","39343D",.25f,0),
        ["Policarbonato_Ambar"] = Material("Direccionales Ámbar","E89022",.70f,.04f,.82f)
    };

    private static Material Material(string name,string hex,float gloss,float metal,float alpha=1)
    {
        string path=MaterialFolder+"/"+name+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat==null)
        {
            mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat,path);
        }
        ColorUtility.TryParseHtmlString("#"+hex,out Color color);
        color.a=alpha;
        mat.SetColor("_BaseColor",color);
        mat.SetFloat("_Smoothness",gloss);
        mat.SetFloat("_Metallic",metal);
        if (alpha<1 || name=="ABS Molduras")
            mat.SetFloat("_Cull",(float)CullMode.Off);
        if (alpha<1)
        {
            mat.SetFloat("_Surface",1);
            mat.SetFloat("_SrcBlend",(float)BlendMode.One);
            mat.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_SrcBlendAlpha",(float)BlendMode.One);
            mat.SetFloat("_DstBlendAlpha",(float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite",0);
            mat.SetOverrideTag("RenderType","Transparent");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.SetShaderPassEnabled("ShadowCaster",false);
            mat.renderQueue=(int)RenderQueue.Transparent;
        }
        EditorUtility.SetDirty(mat);
        return mat;
    }
}
