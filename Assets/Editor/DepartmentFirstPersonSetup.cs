using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

internal static class DepartmentFirstPersonSetup
{
    private const string ScenePath = "Assets/Scenes/Departamento.unity";
    private const string InputPath = "Assets/Departamento/Input/Recorrido.inputactions";
    private const string SetupRoot = "11 Recorrido en primera persona";

    [MenuItem("Departamento/Configurar recorrido en primera persona")]
    internal static void InstallOnExistingScene()
    {
        var scene = SceneManager.GetSceneByPath(ScenePath);
        if (!scene.isLoaded) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        Install(scene);
        if (!EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("No se pudo guardar el recorrido.");
        AssetDatabase.SaveAssets();
    }

    internal static void Install(Scene scene)
    {
        var existingRoots = scene.GetRootGameObjects();
        if (existingRoots.Any(root => root.name == SetupRoot)) return;

        var existingObjects = existingRoots.SelectMany(root => root.GetComponentsInChildren<Transform>(true)).ToArray();
        Transform Find(string name) => existingObjects.Single(item => item.name == name);
        var configurations = new[]
        {
            ("Sala/comedor", "Foco sala y comedor", new Vector3(2.87f,1.24f,.084f), Vector3.forward),
            ("Cocina", "Foco cocina", new Vector3(5.385f,1.24f,2.85f), Vector3.right),
            ("Recámara 1", "Foco recámara 1", new Vector3(2.40f,1.24f,4.084f), Vector3.forward),
            ("Recámara 2", "Foco recámara 2", new Vector3(5.18f,1.24f,4.084f), Vector3.forward),
            ("Baño", "Foco baño", new Vector3(8.91f,1.24f,4.084f), Vector3.forward),
            ("Cochera", "Foco exterior cochera", new Vector3(10.084f,1.24f,1.04f), Vector3.right)
        };
        var lights = configurations.Select(item => Find(item.Item2)).ToArray();
        var diffusers = configurations.Select(item => Find("Difusor " + item.Item2).GetComponent<Renderer>()).ToArray();
        var vehicle = Find("07 Cochera").Find("Volkswagen New Beetle rosa");
        var cameraGroup = Find("10 Cámaras de recorrido");
        var mirror = Find("Espejo de vidrio plateado").GetComponent<DepartmentMirror>();
        var trim = AssetDatabase.LoadAssetAtPath<Material>("Assets/Departamento/Materials/Porcelana marfil esmaltada.mat");
        var rocker = AssetDatabase.LoadAssetAtPath<Material>("Assets/Departamento/Materials/ABS negro satinado.mat");
        var footsteps = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Departamento/Audio/Paso_interior.wav");
        var click = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Departamento/Audio/Interruptor.wav");
        var actions = LoadActions();
        var rootObject = new GameObject(SetupRoot);
        SceneManager.MoveGameObjectToScene(rootObject, scene);
        Transform root = rootObject.transform;

        foreach (var meshFilter in existingObjects.Select(item => item.GetComponent<MeshFilter>()).Where(item => item != null))
        {
            if (meshFilter.sharedMesh == null || meshFilter.transform.IsChildOf(vehicle) ||
                meshFilter.GetComponent<Collider>() != null) continue;
            var box = meshFilter.gameObject.AddComponent<BoxCollider>();
            box.center = meshFilter.sharedMesh.bounds.center;
            box.size = meshFilter.sharedMesh.bounds.size;
        }

        if (vehicle.GetComponent<Collider>() == null)
        {
            var body = vehicle.gameObject.AddComponent<BoxCollider>();
            body.center = new Vector3(0,.78f,0);
            body.size = new Vector3(1.73f,1.56f,4.15f);
        }

        var tour = cameraGroup.GetComponent<DepartmentTour>();
        if (tour != null) tour.enabled = false;
        foreach (var camera in cameraGroup.GetComponentsInChildren<Camera>()) camera.enabled = false;

        var player = Child(root,"Jugador",new Vector3(2.20f,-.058f,-1.55f));
        player.gameObject.tag = "Player";
        player.gameObject.layer = 2; // Excluye la cápsula de los rayos de interacción.
        var controller = player.gameObject.AddComponent<CharacterController>();
        controller.height = 1.78f;
        controller.radius = .22f;
        controller.center = new Vector3(0,.89f,0);
        controller.skinWidth = .023f;
        controller.stepOffset = .25f;
        controller.minMoveDistance = 0;

        var stepSource = player.gameObject.AddComponent<AudioSource>();
        stepSource.playOnAwake = false;
        stepSource.spatialBlend = 0;
        stepSource.volume = .39f;

        var eyes = Child(player,"Cámara de primera persona",new Vector3(0,1.65f,0));
        eyes.gameObject.tag = "MainCamera";
        var firstPerson = eyes.gameObject.AddComponent<Camera>();
        firstPerson.nearClipPlane = .065f;
        firstPerson.farClipPlane = 110;
        firstPerson.fieldOfView = 69;
        firstPerson.clearFlags = CameraClearFlags.SolidColor;
        firstPerson.backgroundColor = new Color(.785f,.843f,.875f);
        eyes.gameObject.AddComponent<AudioListener>();
        mirror.Configure(firstPerson,Shader.Find("Departamento/Espejo"));

        Text prompt = AddPrompt(root);
        var movement = player.gameObject.AddComponent<Script_Moves>();
        movement.Configure(actions["Mover"],actions["Mirar"],actions["Interactuar"],actions["Liberar cursor"],
            actions["Capturar cursor"],eyes,prompt,footsteps);

        var switches = Child(root,"Apagadores de pared",Vector3.zero);
        for (int i=0;i<configurations.Length;i++)
        {
            var (area,_,position,normal) = configurations[i];
            var outlet = Child(switches,"Apagador " + area,position);
            outlet.rotation = Quaternion.LookRotation(normal);
            Plate(outlet,"Placa",new Vector3(0,0,.012f),new Vector3(.072f,.115f,.024f),trim);
            Plate(outlet,"Tecla",new Vector3(0,0,.028f),new Vector3(.039f,.064f,.013f),rocker);
            var face = Child(outlet,"Punto de interacción",new Vector3(0,.01f,.063f));

            var trigger = outlet.gameObject.AddComponent<BoxCollider>();
            trigger.center = new Vector3(0,-.28f,.58f);
            trigger.size = new Vector3(1.45f,1.9f,1.14f);
            trigger.isTrigger = true;

            var audio = outlet.gameObject.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.spatialBlend = 1;
            audio.minDistance = .6f;
            audio.maxDistance = 3;
            audio.volume = .7f;

            var item = outlet.gameObject.AddComponent<lightSwitch>();
            Kinematic(outlet.GetComponent<Rigidbody>());
            item.Configure(new List<GameObject> { lights[i].gameObject },new[] { diffusers[i] },
                           face,audio,click);
        }

        AddRoofAccess(root,"Subida exterior junto al muro poniente",new Vector3(-.83f,.66f,2.62f),
            new Vector3(1.14f,3.079f,2.60f),"Presiona E para subir a la azotea");
        AddRoofAccess(root,"Bajada junto al registro de la azotea",new Vector3(1.14f,3.87f,2.60f),
            new Vector3(-.83f,-.19f,2.62f),"Presiona E para bajar de la azotea");
        EditorSceneManager.MarkSceneDirty(scene);
    }

    private static Dictionary<string,InputActionReference> LoadActions()
    {
        if (AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath) == null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(InputPath));
            var asset = ScriptableObject.CreateInstance<InputActionAsset>();
            var map = asset.AddActionMap("Recorrido");
            map.AddAction("Mover",InputActionType.Value,expectedControlLayout:"Vector2")
                .AddCompositeBinding("2DVector").With("Up","<Keyboard>/w").With("Down","<Keyboard>/s")
                .With("Left","<Keyboard>/a").With("Right","<Keyboard>/d");
            map.AddAction("Mirar",InputActionType.Value,"<Mouse>/delta",expectedControlLayout:"Vector2");
            map.AddAction("Interactuar",InputActionType.Button,"<Keyboard>/e");
            map.AddAction("Liberar cursor",InputActionType.Button,"<Keyboard>/escape");
            map.AddAction("Capturar cursor",InputActionType.Button,"<Mouse>/leftButton");
            File.WriteAllText(InputPath,asset.ToJson());
            UnityEngine.Object.DestroyImmediate(asset);
            AssetDatabase.ImportAsset(InputPath,ImportAssetOptions.ForceSynchronousImport);
        }
        return AssetDatabase.LoadAllAssetsAtPath(InputPath).OfType<InputActionReference>()
            .GroupBy(reference => reference.action.name).ToDictionary(group => group.Key,group => group.First());
    }

    private static Transform Child(Transform root,string name,Vector3 localPosition)
    {
        var item = new GameObject(name).transform;
        item.SetParent(root,false);
        item.localPosition = localPosition;
        return item;
    }

    private static void Plate(Transform root,string name,Vector3 position,Vector3 scale,Material material)
    {
        var detail = GameObject.CreatePrimitive(PrimitiveType.Cube);
        detail.name = name;
        detail.transform.SetParent(root,false);
        detail.transform.localPosition = position;
        detail.transform.localScale = scale;
        detail.GetComponent<Renderer>().sharedMaterial = material;
        UnityEngine.Object.DestroyImmediate(detail.GetComponent<Collider>());
    }

    private static Text AddPrompt(Transform root)
    {
        var canvasObject = new GameObject("Interfaz del recorrido",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));
        canvasObject.transform.SetParent(root,false);
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280,720);
        scaler.matchWidthOrHeight = .5f;
        var label = new GameObject("Mensaje de interacción",typeof(RectTransform),typeof(Text),typeof(Outline));
        label.transform.SetParent(canvasObject.transform,false);
        var rectangle = label.GetComponent<RectTransform>();
        rectangle.anchorMin = new Vector2(.1f,.09f);
        rectangle.anchorMax = new Vector2(.9f,.15f);
        rectangle.offsetMin = Vector2.zero;
        rectangle.offsetMax = Vector2.zero;
        var message = label.GetComponent<Text>();
        message.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        message.fontSize = 21;
        message.fontStyle = FontStyle.Bold;
        message.alignment = TextAnchor.MiddleCenter;
        message.color = Color.white;
        message.raycastTarget = false;
        label.GetComponent<Outline>().effectDistance = new Vector2(1,-1);
        message.enabled = false;
        return message;
    }

    private static void AddRoofAccess(Transform root,string name,Vector3 location,Vector3 landing,string message)
    {
        var access = Child(root,name,location);
        var trigger = access.gameObject.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(.85f,1.65f,1.03f);
        access.gameObject.AddComponent<DepartmentRoofAccess>().Configure(landing,message);
        Kinematic(access.GetComponent<Rigidbody>());
    }

    private static void Kinematic(Rigidbody body)
    {
        body.isKinematic = true;
        body.useGravity = false;
    }
}

