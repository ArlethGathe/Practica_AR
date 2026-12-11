using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public class lightSwitch : MonoBehaviour
{
    public const string Prompt = "Presiona E para encender/apagar la luz";

    [Header("Luces")]
    [SerializeField] private List<GameObject> light = new();
    [SerializeField] private Renderer[] diffusers;
    [SerializeField] private Transform reachableFace;

    [Header("AudiosFX")]
    [SerializeField] private AudioSource playerAudio;
    [SerializeField] private AudioClip fxAudioClip;

    private MaterialPropertyBlock properties;
    private static readonly int Emission = Shader.PropertyToID("_EmissionColor");

    public void Configure(List<GameObject> lights, Renderer[] shades, Transform face,
                          AudioSource audioSource, AudioClip click)
    {
        light = lights;
        diffusers = shades;
        reachableFace = face;
        playerAudio = audioSource;
        fxAudioClip = click;
    }

    private void Awake() => properties = new MaterialPropertyBlock();

    private void OnTriggerEnter(Collider other) => SetNearby(other, true);
    private void OnTriggerStay(Collider other) => SetNearby(other, true);
    private void OnTriggerExit(Collider other) => SetNearby(other, false);

    private void SetNearby(Collider other, bool nearby)
    {
        if (other.TryGetComponent<Script_Moves>(out var player))
            player.SetNearby(this, nearby);
    }

    internal bool CanReach(Vector3 eye)
    {
        Vector3 target = reachableFace != null ? reachableFace.position : transform.position;
        return !Physics.Linecast(eye, target, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    internal void Toggle()
    {
        bool on = !light.Exists(item => item != null && item.activeSelf);
        foreach (var item in light)
            if (item != null) item.SetActive(on);

        if (diffusers != null)
        {
            foreach (var shade in diffusers)
            {
                if (shade == null || shade.sharedMaterial == null) continue;
                shade.GetPropertyBlock(properties);
                properties.SetColor(Emission, on ? shade.sharedMaterial.GetColor(Emission) : Color.black);
                shade.SetPropertyBlock(properties);
            }
        }

        if (fxAudioClip != null && playerAudio != null)
            playerAudio.PlayOneShot(fxAudioClip);
    }
}

