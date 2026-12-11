using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.ARCore;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Management;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;

public sealed class ConfigureCasaGatheAR : IPreprocessBuildWithReport
{
    private const string SettingsAsset = "Assets/AR/Ajustes XR.asset";

    public int callbackOrder => -1000;

    [InitializeOnLoadMethod]
    private static void ConfigureWhenAndroidIsActive() =>
        EditorApplication.delayCall += () =>
        {
            if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android && !EditorApplication.isPlayingOrWillChangePlaymode)
                ConfigureAndroid();
        };

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.Android)
            throw new BuildFailedException("CasaGathe AR se compila para Android.");
        ConfigureAndroid();
    }

    [MenuItem("CasaGathe AR/Configurar Android")]
    public static void ConfigureAndroid()
    {
        if (!EditorBuildSettings.TryGetConfigObject<XRGeneralSettingsPerBuildTarget>(
                XRGeneralSettings.k_SettingsKey, out var settings))
        {
            settings = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(SettingsAsset);
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(settings,SettingsAsset);
            }
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey,settings,true);
        }

        const BuildTargetGroup group = BuildTargetGroup.Android;
        if (settings.SettingsForBuildTarget(group) == null)
            settings.CreateDefaultSettingsForBuildTarget(group);
        if (settings.SettingsForBuildTarget(group).Manager == null)
            settings.CreateDefaultManagerSettingsForBuildTarget(group);
        var android = settings.SettingsForBuildTarget(group);
        PrefillRenderers();
        if (!android.Manager.activeLoaders.Any(loader => loader is ARCoreLoader) &&
            !XRPackageMetadataStore.AssignLoader(android.Manager,typeof(ARCoreLoader).FullName,group))
            throw new BuildFailedException("No se pudo configurar el proveedor de ARCore.");
        android.InitManagerOnStart = true;
        EditorUtility.SetDirty(android);
        EditorUtility.SetDirty(settings);

        PlayerSettings.productName = "CasaGathe AR";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.arlethgathe.casagathe.ar");
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[] {GraphicsDeviceType.OpenGLES3});
        AssetDatabase.SaveAssets();
    }

    private static void PrefillRenderers()
    {
        foreach (string path in new[] {"Assets/Settings/Mobile_Renderer.asset","Assets/Settings/PC_Renderer.asset"})
        {
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path);
            if (renderer == null) throw new BuildFailedException("Falta el renderizador URP: "+path);
            var serialized = new SerializedObject(renderer);
            var mode = serialized.FindProperty("m_RenderingMode");
            if (mode != null)
            {
                mode.intValue=0; // Forward.
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            if (renderer.rendererFeatures.Any(feature => feature is ARBackgroundRendererFeature)) continue;
            var background = ScriptableObject.CreateInstance<ARBackgroundRendererFeature>();
            background.name = "Fondo de cámara AR";
            AssetDatabase.AddObjectToAsset(background,renderer);
            renderer.rendererFeatures.Add(background);
            renderer.SetDirty();
            EditorUtility.SetDirty(renderer);
        }
    }
}
