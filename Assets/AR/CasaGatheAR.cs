using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public sealed class CasaGatheAR : MonoBehaviour
{
    private readonly List<ARRaycastHit> hits = new();
    private Transform model;
    private Transform roof;
    private Camera view;
    private ARRaycastManager raycasts;
    private ARPlaneManager planes;
    private ARAnchorManager anchors;
    private ARAnchor anchor;
    private bool placing;
    private bool preview;
    private string feedback;
    private float orbit = 28f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Launch()
    {
        if (SceneManager.GetActiveScene().name != "Departamento") return;
        new GameObject("CasaGathe AR").AddComponent<CasaGatheAR>();
    }

    private void Awake()
    {
        preview = Application.isEditor;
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
        model.localScale = Vector3.one * .075f;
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
        if (!preview)
        {
            var origin = rig.AddComponent<XROrigin>();
            origin.Camera = view;
            origin.CameraFloorOffsetObject = view.gameObject;
            origin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Device;
            origin.CameraYOffset = 0;
            view.gameObject.AddComponent<ARCameraManager>();
            view.gameObject.AddComponent<ARCameraBackground>();
            var tracking = view.gameObject.AddComponent<TrackedPoseDriver>();
            tracking.positionInput = new InputActionProperty(new InputAction(binding:"<XRHMD>/centerEyePosition"));
            tracking.rotationInput = new InputActionProperty(new InputAction(binding:"<XRHMD>/centerEyeRotation"));
            raycasts = rig.AddComponent<ARRaycastManager>();
            planes = rig.AddComponent<ARPlaneManager>();
            planes.requestedDetectionMode = PlaneDetectionMode.Horizontal;
            anchors = rig.AddComponent<ARAnchorManager>();
            model.gameObject.SetActive(false);
            new GameObject("Sesión AR").AddComponent<ARSession>().attemptUpdate = true;
        }
        rig.SetActive(true);
        if (preview) SetPreviewCamera();
    }

    private void Update()
    {
        if (preview)
        {
            if (Mouse.current?.leftButton.isPressed == true)
            {
                orbit += Mouse.current.delta.ReadValue().x * .27f;
                SetPreviewCamera();
            }
            return;
        }

        var screen = Touchscreen.current;
        if (screen == null || !screen.primaryTouch.press.wasPressedThisFrame) return;
        Vector2 touch = screen.primaryTouch.position.ReadValue();
        if (anchor != null)
        {
            Vector2 ui = new Vector2(touch.x,Screen.height-touch.y)/UIScale;
            if (roof != null && InteriorButton.Contains(ui))
                roof.gameObject.SetActive(!roof.gameObject.activeSelf);
            else if (ResetButton.Contains(ui)) ResetPlacement();
            return;
        }
        if (placing || ARSession.state != ARSessionState.SessionTracking || touch.y < Screen.height*.17f) return;
        if (!raycasts.Raycast(touch,hits,TrackableType.PlaneWithinPolygon))
        {
            feedback = "Aún no hay una superficie detectada en ese punto.";
            return;
        }
        Place(hits[0].pose);
    }

    private async void Place(Pose hit)
    {
        Vector3 facing = view.transform.position-hit.position;
        facing.y = 0;
        var pose = new Pose(hit.position,facing.sqrMagnitude > .001f
            ? Quaternion.LookRotation(-facing) : Quaternion.identity);
        placing = true;
        try
        {
            var result = await anchors.TryAddAnchorAsync(pose);
            if (this == null) return;
            if (!result.status.IsSuccess())
            {
                feedback = "No se pudo fijar la maqueta. Toca otra parte de la superficie.";
                return;
            }
            anchor = result.value;
            model.SetParent(anchor.transform,false);
            model.localPosition = Vector3.zero;
            model.localRotation = Quaternion.identity;
            model.gameObject.SetActive(true);
            feedback = null;
        }
        finally { if (this != null) placing = false; }
    }

    private void ResetPlacement()
    {
        model.SetParent(transform,false);
        model.gameObject.SetActive(false);
        if (anchor != null) Destroy(anchor.gameObject);
        anchor = null;
        feedback = null;
    }

    private void SetPreviewCamera()
    {
        view.transform.position = Quaternion.Euler(0,orbit,0) * new Vector3(0,1.12f,-1.72f);
        view.transform.LookAt(Vector3.up*.10f);
    }

    private void OnGUI()
    {
        float scale = UIScale;
        Matrix4x4 previous = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale,scale,1));
        float w = Screen.width/scale;
        string message = preview ? "Vista previa · Arrastra para girar" :
            placing ? "Fijando la maqueta…" : anchor != null ? "Maqueta colocada · Rodéala con el celular" :
            feedback ?? SessionMessage();
        GUI.Box(new Rect(12,12,w-24,48),message);
        if (roof != null && (preview || anchor != null))
        {
            string label = roof.gameObject.activeSelf ? "Ver interior" : "Ver azotea";
            if (preview)
            {
                if (GUI.Button(InteriorButton,label)) roof.gameObject.SetActive(!roof.gameObject.activeSelf);
            }
            else GUI.Box(InteriorButton,label,GUI.skin.button);
        }
        if (!preview && anchor != null) GUI.Box(ResetButton,"Volver a colocar",GUI.skin.button);
        GUI.matrix = previous;
    }

    private static float UIScale => Mathf.Max(.6f,Mathf.Min(Screen.width/420f,Screen.height/380f));
    private static Rect InteriorButton => new Rect(12,Screen.height/UIScale-52,(Screen.width/UIScale-34)/2,40);
    private static Rect ResetButton => new Rect(Screen.width/UIScale/2+5,Screen.height/UIScale-52,(Screen.width/UIScale-34)/2,40);

    private static string SessionMessage() => ARSession.state switch
    {
        ARSessionState.Unsupported => "Este dispositivo no es compatible con ARCore.",
        ARSessionState.NeedsInstall or ARSessionState.Installing => "Instalando los servicios de realidad aumentada…",
        ARSessionState.SessionTracking => "Apunta a una mesa o al piso y toca para colocar.",
        _ => "Mueve el celular lentamente para detectar la superficie."
    };
}
