using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static partial class DepartmentBuilder
{
    private const string ScenePath = "Assets/Scenes/Departamento.unity";
    private const string Art = "Assets/Departamento";
    private static readonly Dictionary<string, Material> Materials = new();
    private static readonly List<Camera> Views = new();
    private static Transform parent;
    private static Material paint, exterior, tile, bathTile, concrete, roof, wood, porcelain, trim;
    private static Material glass, wine, pet, steel, chrome, rubber, black, linen, quilt, whiteSteel, pe;
    private static Material sage, copper, brass, screen, red, amber, diffuser;

    [MenuItem("Departamento/Construir escena")]
    public static void Build()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Materials.Clear();
        Views.Clear();
        foreach (string folder in new[] { Art, Art + "/Materials", Art + "/Textures", Art + "/Models" })
            Directory.CreateDirectory(folder);
        AssetDatabase.Refresh();
        MakeMaterials();

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(.72f,.76f,.83f);
        RenderSettings.ambientEquatorColor = new Color(.45f,.43f,.40f);
        RenderSettings.ambientGroundColor = new Color(.25f,.23f,.21f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = Hex("CDD8DD");
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = .007f;

        parent = Group("01 Arquitectura");
        Architecture();
        Dining();
        Kitchen();
        Bedroom(true);
        Bedroom(false);
        Bathroom();
        Garage();
        Rooftop();

        parent = Group("09 Entorno e iluminación");
        Box("Terreno", 5,-.31f,4, 180,.2f,180, Mat("Suelo mineral","98978B",.15f,0,"mineral",125,124));
        Box("Andador de entrada", 2.2f,-.135f,-1.25f, 1.5f,.13f,2.5f,concrete);
        var sun = New("Sol exterior",new Vector3(0,8,0)).AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.transform.rotation = Quaternion.Euler(49,-37,0);
        sun.color = Hex("FFF1DA");
        sun.intensity = 1.65f;
        sun.shadows = LightShadows.Soft;

        parent = Group("10 Cámaras de recorrido");
        View("1 Exterior y azotea",15,9,-12,6.1f,1.35f,3.3f,40);
        View("2 Sala y comedor",.75f,1.74f,.68f,4,1.03f,2.18f,74);
        View("3 Cocina",6.66f,1.75f,2.79f,8.59f,1.03f,1.12f,72);
        View("4 Recámara 1",0.55f,1.72f,4.34f,2.02f,1.16f,6.84f,71);
        View("5 Recámara 2",4.3f,1.7f,4.3f,6.1f,1.04f,6.9f,71);
        View("6 Baño",8.07f,1.68f,4.18f,8.9f,.95f,7.3f,74);
        View("7 Cochera",16,2.85f,-.6f,11.85f,.8f,3.35f,61);
        View("8 Depósitos de la azotea",8.10f,5.24f,1.92f,5.05f,3.65f,4.84f,57);
        View("9 Vajilla y encino",3.68f,1.67f,.76f,3.68f,.85f,1.98f,54);
        GameObject.Find("Espejo de vidrio plateado").GetComponent<DepartmentMirror>()
            .Configure(Views[3],Shader.Find("Departamento/Espejo"));
        parent.gameObject.AddComponent<DepartmentTour>().SetViews(Views.ToArray());
        Views[0].gameObject.tag = "MainCamera";

        Validate();
        DepartmentFirstPersonSetup.Install(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, ScenePath))
            throw new InvalidOperationException("No se pudo guardar la escena.");
        AssetDatabase.SaveAssets();
        Debug.Log(Report());
        if (!Application.isBatchMode)
            Selection.activeObject = Views[0].gameObject;
    }

    private static Transform Group(string name) => new GameObject(name).transform;

    private static GameObject New(string name, Vector3 position)
    {
        var item = new GameObject(name);
        item.transform.SetParent(parent);
        item.transform.position = position;
        return item;
    }

    private static Transform Part(string name, float x, float y, float z) =>
        New(name, new Vector3(x,y,z)).transform;

    private static GameObject Primitive(string name, PrimitiveType type, float x,float y,float z,
                                        float width,float height,float depth, Material material)
    {
        var item = GameObject.CreatePrimitive(type);
        item.name = name;
        item.transform.SetParent(parent);
        item.transform.position = new Vector3(x,y,z);
        item.transform.localScale = new Vector3(width,height,depth);
        item.GetComponent<Renderer>().sharedMaterial = material;
        return item;
    }

    private static GameObject Box(string n,float x,float y,float z,float w,float h,float d,Material m) =>
        Primitive(n,PrimitiveType.Cube,x,y,z,w,h,d,m);

    private static GameObject Ellipsoid(string n,float x,float y,float z,float w,float h,float d,Material m) =>
        Primitive(n,PrimitiveType.Sphere,x,y,z,w,h,d,m);

    private static GameObject Rod(string name, Vector3 from, Vector3 to, float diameter, Material material)
    {
        Vector3 middle = (from + to) * .5f;
        var item = Primitive(name,PrimitiveType.Cylinder,middle.x,middle.y,middle.z,
                             diameter,Vector3.Distance(from,to)*.5f,diameter,material);
        item.transform.up = (to-from).normalized;
        return item;
    }

    private static void View(string name,float x,float y,float z,float tx,float ty,float tz,float fov)
    {
        var camera = New(name,new Vector3(x,y,z)).AddComponent<Camera>();
        camera.transform.LookAt(new Vector3(tx,ty,tz));
        camera.fieldOfView = fov;
        camera.nearClipPlane = .045f;
        camera.farClipPlane = 110;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Hex("C8D7DF");
        camera.enabled = Views.Count == 0;
        Views.Add(camera);
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color color);
        return color;
    }

    private static void MakeMaterials()
    {
        paint = Mat("Pintura interior marfil","E2DACE",.24f,0,"estuco");
        exterior = Mat("Aplanado exterior arena","C5AB88",.26f,0,"estuco");
        tile = Mat("Loseta mate con juntas","BDB3A2",.35f,0,"loseta",6,5);
        bathTile = Mat("Cerámica esmaltada verde salvia","8EA9A1",.67f,0,"azulejo",4,4);
        concrete = Mat("Concreto escobillado","A5A39B",.28f,0,"cemento",5,5);
        roof = Mat("Impermeabilizante terracota","AD6854",.26f,0,"membrana",8,7);
        wood = Mat("Encino aceitado","A7754C",.42f,0,"encino",2,1);
        porcelain = Mat("Porcelana marfil esmaltada","F4EFE2",.85f,0,"esmalte");
        trim = Mat("Aluminio anodizado oscuro","434C48",.52f,.69f,"cepillado");
        glass = Mat("Vidrio incoloro","DFF7FB",.96f,0,null,1,1,.29f);
        wine = Mat("Vidrio verde de botella","304525",.91f,0,null,1,1,.82f);
        pet = Mat("PET azul translúcido","529CC9",.82f,0,"esmalte",1,1,.51f);
        steel = Mat("Acero galvanizado","959B9C",.51f,.78f,"galvanizado");
        chrome = Mat("Cromo pulido","D0D7DC",.94f,.93f);
        rubber = Mat("Caucho de neumático","29282A",.29f,0,"caucho");
        black = Mat("ABS negro satinado","252928",.45f,0,"estuco");
        linen = Mat("Lino crudo","E9DFCB",.18f,0,"tejido",4,4);
        quilt = Mat("Textil verde tejido","648477",.19f,0,"tejido",4,4);
        whiteSteel = Mat("Acero pintado blanco","E9E8DF",.66f,.04f,"esmalte");
        pe = Mat("Polietileno negro mate","202023",.15f,0,"polietileno");
        pe.SetFloat("_BumpScale",.07f);
        sage = Mat("Laca de cocina salvia","667870",.45f,0,"esmalte");
        copper = Mat("Cobre de conexión","B67045",.62f,.73f,"cepillado");
        brass = Mat("Latón de válvulas","BC974C",.63f,.7f,"cepillado");
        screen = Mat("Vidrio oscuro de pantalla","1D2934",.91f,.19f);
        red = Mat("Lente roja","A53527",.74f,0);
        amber = Mat("Lente ámbar","DE882B",.78f,0);
        diffuser = Mat("Difusor opalino","FFF6DF",.66f,0);
        diffuser.EnableKeyword("_EMISSION");
        diffuser.SetColor("_EmissionColor",Hex("FFF1CA")*1.65f);
    }

    private static Material Mat(string name,string color,float gloss,float metal,string pattern=null,
                                float u=1,float v=1,float alpha=1)
    {
        if (Materials.TryGetValue(name,out var cached)) return cached;
        string path = Art + "/Materials/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material,path);
        }

        Color tint = Hex(color);
        tint.a = alpha;
        material.SetColor("_BaseColor",tint);
        material.SetFloat("_Smoothness",gloss);
        material.SetFloat("_Metallic",metal);
        if (pattern != null)
        {
            material.SetTexture("_BaseMap", Texture(pattern,false));
            material.SetTexture("_BumpMap", Texture(pattern,true));
            material.SetTextureScale("_BaseMap",new Vector2(u,v));
            material.SetFloat("_BumpScale", pattern switch { "estuco" => .035f, "esmalte" => .075f, "membrana" => .13f, "encino" => .14f, _ => .18f });
            material.EnableKeyword("_NORMALMAP");
        }
        if (alpha < 1)
        {
            material.SetFloat("_Surface",1);
            material.SetFloat("_SrcBlend",(float)BlendMode.One);
            material.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha",(float)BlendMode.One);
            material.SetFloat("_DstBlendAlpha",(float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite",0);
            material.SetOverrideTag("RenderType","Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            material.renderQueue = (int)RenderQueue.Transparent;
        }
        Materials.Add(name,material);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Texture2D Texture(string pattern,bool normal)
    {
        string path = Art + "/Textures/" + pattern + (normal ? "_normal" : "_color") + ".png";
        var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (existing != null) return existing;
        const int size = 256;
        var image = new Texture2D(size,size,TextureFormat.RGB24,false,true);
        var pixels = new Color32[size*size];
        float[,] height = new float[size,size];
        float[,] tone = new float[size,size];
        var random = new System.Random(371 + pattern.Length);
        for (int y=0;y<size;y++)
        for (int x=0;x<size;x++)
        {
            float u = x * (Mathf.PI*2/size), v = y * (Mathf.PI*2/size);
            float fine = (float)random.NextDouble()-.5f;
            float mottling = Mathf.Sin(u*7+Mathf.Cos(v*5))*Mathf.Cos(v*9+Mathf.Sin(u*3));
            float surface = pattern switch
            {
                "encino" => Mathf.Sin(19*v + 1.3f*Mathf.Sin(u*2+v*3) + .34f*Mathf.Sin(v*27+u*4))*.35f + fine*.09f,
                "tejido" => Mathf.Sin(u*48)*Mathf.Sin(v*48)*.36f + fine*.1f,
                "loseta" or "azulejo" => Mathf.Min(x,y)<3 || Mathf.Max(x,y)>253 ? -.95f : mottling*.13f+fine*.1f,
                "cemento" => mottling*.26f+fine*.36f+Mathf.Sin(v*90)*.12f,
                "membrana" => mottling*.23f+fine*.38f+(x<4 ? -.22f : 0),
                "cepillado" => Mathf.Sin(v*95)*.16f+fine*.13f,
                "galvanizado" => mottling*.34f+fine*.18f,
                "esmalte" => fine*.055f,
                "polietileno" => mottling*.13f+fine*.46f,
                "caucho" => fine*.3f,
                _ => mottling*.14f+fine*.23f
            };
            height[x,y] = surface;
            tone[x,y] = Mathf.Clamp01(.92f + surface*(pattern=="encino" ? .34f : .22f));
        }
        for (int y=0;y<size;y++)
        for (int x=0;x<size;x++)
        {
            float value = tone[x,y];
            Vector3 n = new Vector3(height[(x+255)%size,y]-height[(x+1)%size,y],
                                    height[x,(y+255)%size]-height[x,(y+1)%size],2f).normalized;
            pixels[y*size+x] = normal ? new Color(n.x*.5f+.5f,n.y*.5f+.5f,n.z*.5f+.5f) :
                                       new Color(value,value,value);
        }
        image.SetPixels32(pixels);
        image.Apply();
        File.WriteAllBytes(path,image.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(image);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.anisoLevel = 4;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static GameObject Profile(string name,string asset,float x,float y,float z,Material material,
                                      params (float y,float radius)[] points)
    {
        string path = Art + "/Models/" + asset + ".asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh == null)
        {
            const int sides = 48;
            var vertices = new List<Vector3>();
            var uv = new List<Vector2>();
            var triangles = new List<int>();
            for (int row=0;row<points.Length;row++)
            for (int side=0;side<=sides;side++)
            {
                float u = (float)side/sides, a = u*2*Mathf.PI;
                vertices.Add(new Vector3(Mathf.Sin(a)*points[row].radius,points[row].y,
                                         Mathf.Cos(a)*points[row].radius));
                uv.Add(new Vector2(u,(float)row/(points.Length-1)));
                int i = row*(sides+1)+side;
                if (row == points.Length-1 || side == sides) continue;
                triangles.AddRange(new[] {i,i+1,i+sides+1,i+1,i+sides+2,i+sides+1});
            }
            mesh = new Mesh { name = asset };
            mesh.SetVertices(vertices);
            mesh.SetUVs(0,uv);
            mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            AssetDatabase.CreateAsset(mesh,path);
        }
        var item = New(name,new Vector3(x,y,z));
        item.AddComponent<MeshFilter>().sharedMesh = mesh;
        item.AddComponent<MeshRenderer>().sharedMaterial = material;
        return item;
    }

    private static void Lamp(string name,float x,float y,float z,float strength=5,float range=4.3f)
    {
        Box("Montura "+name,x,y+.045f,z,.27f,.06f,.27f,trim);
        Ellipsoid("Difusor "+name,x,y,z,.24f,.08f,.24f,diffuser);
        var light = New(name,new Vector3(x,y-.1f,z)).AddComponent<Light>();
        light.type = LightType.Point;
        light.range = range;
        light.intensity = strength * .57f;
        light.color = Hex("FFF1DF");
        light.shadows = LightShadows.None;
    }
}





