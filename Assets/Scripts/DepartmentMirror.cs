using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Renderer))]
public sealed class DepartmentMirror : MonoBehaviour
{
    [SerializeField] private Camera roomCamera;
    [SerializeField] private Shader reflectionShader;
    private Camera reflectionCamera;
    private RenderTexture reflection;
    private Material surface;
    private Material originalSurface;

    public void Configure(Camera camera, Shader shader)
    {
        roomCamera = camera;
        reflectionShader = shader;
    }

    private void LateUpdate()
    {
        if (roomCamera == null || !roomCamera.isActiveAndEnabled || reflectionShader == null) return;
        Vector3 normal = -transform.right;
        if (Vector3.Dot(roomCamera.transform.position-transform.position,normal) <= .035f) return;
        if (!GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(roomCamera),
                                           GetComponent<Renderer>().bounds)) return;
        if (reflectionCamera == null) CreateReflection();
        Vector3 planePoint = transform.position + normal * .023f;
        Transform view = roomCamera.transform;
        float distance = Vector3.Dot(view.position-planePoint,normal);
        reflectionCamera.CopyFrom(roomCamera);
        reflectionCamera.enabled = false;
        reflectionCamera.targetTexture = reflection;
        reflectionCamera.cullingMask &= ~(1 << gameObject.layer);
        reflectionCamera.aspect = roomCamera.aspect;
        reflectionCamera.transform.SetPositionAndRotation(view.position-2*distance*normal,
            Quaternion.LookRotation(Vector3.Reflect(view.forward,normal),Vector3.Reflect(view.up,normal)));

        Matrix4x4 worldToCamera = reflectionCamera.worldToCameraMatrix;
        Vector3 point = worldToCamera.MultiplyPoint(planePoint);
        Vector3 direction = worldToCamera.MultiplyVector(normal).normalized;
        reflectionCamera.projectionMatrix = reflectionCamera.CalculateObliqueMatrix(
            new Vector4(direction.x,direction.y,direction.z,-Vector3.Dot(point,direction)));
        RenderPipeline.SubmitRenderRequest(reflectionCamera,
            new UniversalRenderPipeline.SingleCameraRequest { destination = reflection });
    }

    private void CreateReflection()
    {
        var view = new GameObject("Cámara de reflejo",typeof(Camera));
        view.hideFlags = HideFlags.HideAndDontSave;
        reflectionCamera = view.GetComponent<Camera>();
        reflectionCamera.enabled = false;
        reflection = new RenderTexture(768,432,24) { name = "Reflejo recámara" };
        surface = new Material(reflectionShader);
        surface.SetTexture("_Reflection",reflection);
        var renderer = GetComponent<Renderer>();
        originalSurface = renderer.sharedMaterial;
        renderer.sharedMaterial = surface;
    }

    private void OnDisable()
    {
        if (surface != null) GetComponent<Renderer>().sharedMaterial = originalSurface;
        if (reflectionCamera != null) Destroy(reflectionCamera.gameObject);
        if (reflection != null) Destroy(reflection);
        if (surface != null) Destroy(surface);
        reflectionCamera = null;
        reflection = null;
        surface = null;
    }
}
