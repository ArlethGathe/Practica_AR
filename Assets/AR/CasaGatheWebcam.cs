using System;
using UnityEngine;

internal sealed class CasaGatheWebcam : IDisposable
{
    private readonly Camera view;
    private readonly Transform model;
    private readonly CasaGatheMarker tracker = new();
    private WebCamTexture feed;
    private GameObject background;
    private Material material;
    private Color32[] frame;
    private float lastSeen = float.NegativeInfinity;
    private float nextFrame;
    private float startTime;

    internal bool IsActive => feed != null;
    internal string Message { get; private set; } = "Vista previa · Arrastra para girar";

    internal CasaGatheWebcam(Camera view, Transform model)
    {
        this.view = view;
        this.model = model;
    }

    internal bool Start()
    {
        var shader = Resources.Load<Shader>("CasaGatheWebcam");
        var devices = WebCamTexture.devices;
        if (devices.Length == 0 || shader == null)
        {
            Message = "Webcam no disponible. Puedes usar la vista previa.";
            return false;
        }
        feed = new WebCamTexture(devices[0].name, 640, 480, 30);
        background = GameObject.CreatePrimitive(PrimitiveType.Quad);
        background.name = "Imagen de la webcam";
        UnityEngine.Object.Destroy(background.GetComponent<Collider>());
        background.transform.SetParent(view.transform, false);
        material = new Material(shader) { mainTexture = feed };
        var renderer = background.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        view.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        model.gameObject.SetActive(false);
        startTime = Time.unscaledTime;
        Message = "Iniciando webcam…";
        feed.Play();
        return true;
    }

    internal void Tick()
    {
        float now = Time.unscaledTime;
        if (feed.width <= 16 || feed.height <= 16)
        {
            if (now - startTime > 5f) Message = "Sin imagen. Comprueba el permiso de cámara en Windows.";
            return;
        }
        float depth = view.farClipPlane * .95f;
        float size = 2f * depth * Mathf.Tan(view.fieldOfView * Mathf.Deg2Rad * .5f);
        background.transform.localPosition = Vector3.forward * depth;
        background.transform.localScale = new Vector3(size * view.aspect * 1.002f, size * 1.002f, 1);
        int rotation = feed.videoRotationAngle;
        bool flip = feed.videoVerticallyMirrored;
        Vector2 origin = CasaGatheMarker.CameraUV(0,0,rotation,flip);
        SetUV("_UvOrigin", origin);
        SetUV("_UvXAxis", CasaGatheMarker.CameraUV(1,0,rotation,flip)-origin);
        SetUV("_UvYAxis", CasaGatheMarker.CameraUV(0,1,rotation,flip)-origin);

        if (feed.didUpdateThisFrame && now >= nextFrame)
        {
            nextFrame = now + .065f;
            frame = feed.GetPixels32(frame?.Length == feed.width * feed.height ? frame : null);
            if (tracker.Detect(frame, feed.width, feed.height, rotation, flip, view.fieldOfView, view.aspect, out var pose))
            {
                float blend = model.gameObject.activeSelf ? .45f : 1f;
                model.SetPositionAndRotation(Vector3.Lerp(model.position, view.transform.TransformPoint(pose.position), blend),
                    Quaternion.Slerp(model.rotation, view.transform.rotation * pose.rotation, blend));
                lastSeen = now;
            }
        }
        bool visible = now - lastSeen < .30f;
        model.gameObject.SetActive(visible);
        Message = visible ? "Marcador detectado · Mueve la cámara para cambiar el ángulo" :
            "Apunta la webcam al marcador completo, con buena luz.";
    }

    private void SetUV(string property, Vector2 value) =>
        material.SetVector(property, new Vector4(value.x,value.y,0,0));

    public void Dispose()
    {
        if (feed == null) return;
        feed.Stop();
        background.SetActive(false);
        UnityEngine.Object.Destroy(background);
        UnityEngine.Object.Destroy(material);
        UnityEngine.Object.Destroy(feed);
        feed = null;
        lastSeen = float.NegativeInfinity;
        Message = "Vista previa · Arrastra para girar";
    }
}
