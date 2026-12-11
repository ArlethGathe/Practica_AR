using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class CasaGatheAR : MonoBehaviour
{
    private Transform model;
    private Transform roof;
    private Camera view;
    private CasaGatheWebcam webcam;
    private float orbit = 28f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Launch()
    {
        if (SceneManager.GetActiveScene().name != "Departamento") return;
        new GameObject("CasaGathe AR").AddComponent<CasaGatheAR>();
    }

    private void Awake()
    {
        model = new GameObject("Maqueta del departamento").transform;
        model.SetParent(transform);
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root == gameObject || root == model.gameObject) continue;
            if (root.name.Length > 2 && root.name.StartsWith("0") && root.name[1] >= '1' && root.name[1] <= '8')
            {
                foreach (var mirror in root.GetComponentsInChildren<DepartmentMirror>(true)) mirror.enabled = false;
                foreach (var collider in root.GetComponentsInChildren<Collider>(true)) collider.enabled = false;
                root.transform.SetParent(model, true);
                root.transform.localPosition -= new Vector3(6.5f,-.26f,3.7f);
                if (root.name.StartsWith("08 ")) roof = root.transform;
                continue;
            }
            root.SetActive(false);
        }
        model.localScale = Vector3.one * .026f;
        RenderSettings.fog = false;
        var sun = new GameObject("Luz de la maqueta").AddComponent<Light>();
        sun.transform.SetParent(transform);
        sun.type = LightType.Directional;
        sun.intensity = 1.3f;
        sun.transform.rotation = Quaternion.Euler(53,-41,0);

        var rig = new GameObject("Origen AR");
        rig.transform.SetParent(transform);
        rig.SetActive(false);
        view = new GameObject("Cámara AR").AddComponent<Camera>();
        view.transform.SetParent(rig.transform,false);
        view.gameObject.tag = "MainCamera";
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = new Color(.11f,.15f,.20f);
        view.nearClipPlane = .025f;
        view.farClipPlane = 25;
        view.fieldOfView = 53;
        rig.SetActive(true);
        SetPreviewCamera();
        webcam = new CasaGatheWebcam(view,model);
    }

    private void Update()
    {
        if (webcam.IsActive)
        {
            webcam.Tick();
            return;
        }
        if (Mouse.current?.leftButton.isPressed == true && Mouse.current.position.ReadValue().y > 70f)
        {
            orbit += Mouse.current.delta.ReadValue().x * .27f;
            SetPreviewCamera();
        }
    }

    private void OnDestroy() => webcam?.Dispose();

    private void ToggleWebcam()
    {
        if (webcam.IsActive)
        {
            webcam.Dispose();
            model.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            model.gameObject.SetActive(true);
            SetPreviewCamera();
            return;
        }
        webcam.Start();
    }

    private void SetPreviewCamera()
    {
        view.transform.position = Quaternion.Euler(0,orbit,0) * new Vector3(0,.39f,-.60f);
        view.transform.LookAt(Vector3.up*.035f);
    }

    private void OnGUI()
    {
        float scale = UIScale;
        Matrix4x4 previous = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale,scale,1));
        float w = Screen.width/scale;
        GUI.Box(new Rect(12,12,w-24,48),webcam.Message);
        if (roof != null && model.gameObject.activeSelf)
        {
            string label = roof.gameObject.activeSelf ? "Ver interior" : "Ver azotea";
            if (GUI.Button(InteriorButton,label)) roof.gameObject.SetActive(!roof.gameObject.activeSelf);
        }
        if (GUI.Button(WebcamButton,webcam.IsActive ? "Vista previa" : "Activar webcam"))
            ToggleWebcam();
        GUI.matrix = previous;
    }

    private static float UIScale => Mathf.Max(.6f,Mathf.Min(Screen.width/420f,Screen.height/380f));
    private static Rect InteriorButton => new Rect(12,Screen.height/UIScale-52,(Screen.width/UIScale-34)/2,40);
    private static Rect WebcamButton => new Rect(Screen.width/UIScale/2+5,Screen.height/UIScale-52,(Screen.width/UIScale-34)/2,40);
}
