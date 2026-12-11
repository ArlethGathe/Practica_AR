using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController), typeof(AudioSource))]
public class Script_Moves : MonoBehaviour
{
    [Header("InputSystem")]
    [SerializeField] private InputActionReference moveValues;
    [SerializeField] private InputActionReference mLook;
    [SerializeField] private InputActionReference interact;
    [SerializeField] private InputActionReference releaseCursor;
    [SerializeField] private InputActionReference captureCursor;

    [Header("Camera")]
    [SerializeField] private Transform viewCamera;
    [SerializeField] private Text interactionPrompt;

    [Header("Speeds")]
    [SerializeField] private float speed = 2.15f;
    [SerializeField] private float rotSpeed = .105f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float stepLength = .85f;

    [Header("AudioClips")]
    [SerializeField] private AudioClip steps;

    private CharacterController characterController;
    private AudioSource audioS;
    private Vector2 moveTo;
    private Vector2 mLookV;
    private float verticalVelocity;
    private float cameraRot;
    private float stepDistance;
    private readonly HashSet<lightSwitch> switches = new();
    private readonly HashSet<DepartmentRoofAccess> roofAccesses = new();

    public void Configure(InputActionReference move, InputActionReference look,
                          InputActionReference use, InputActionReference release,
                          InputActionReference capture, Transform eyes, Text prompt, AudioClip footsteps)
    {
        moveValues = move;
        mLook = look;
        interact = use;
        releaseCursor = release;
        captureCursor = capture;
        viewCamera = eyes;
        interactionPrompt = prompt;
        steps = footsteps;
    }

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        audioS = GetComponent<AudioSource>();
    }

    private void Start() => SetCursorLocked(true);

    private void OnEnable()
    {
        if (moveValues != null)
        {
            moveValues.action.performed += MoveAction;
            moveValues.action.canceled += StopPlayer;
            moveValues.action.Enable();
        }
        if (mLook != null)
        {
            mLook.action.performed += MouseMotion;
            mLook.action.canceled += MouseStop;
            mLook.action.Enable();
        }
        interact?.action.Enable();
        releaseCursor?.action.Enable();
        captureCursor?.action.Enable();
    }

    private void OnDisable()
    {
        if (moveValues != null)
        {
            moveValues.action.performed -= MoveAction;
            moveValues.action.canceled -= StopPlayer;
            moveValues.action.Disable();
        }
        if (mLook != null)
        {
            mLook.action.performed -= MouseMotion;
            mLook.action.canceled -= MouseStop;
            mLook.action.Disable();
        }
        interact?.action.Disable();
        releaseCursor?.action.Disable();
        captureCursor?.action.Disable();
        moveTo = Vector2.zero;
        mLookV = Vector2.zero;
        SetCursorLocked(false);
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused) SetCursorLocked(false);
    }

    private void MouseMotion(InputAction.CallbackContext context) => mLookV = context.ReadValue<Vector2>();
    private void MouseStop(InputAction.CallbackContext context) => mLookV = Vector2.zero;
    private void MoveAction(InputAction.CallbackContext context) => moveTo = context.ReadValue<Vector2>();

    private void StopPlayer(InputAction.CallbackContext context)
    {
        moveTo = Vector2.zero;
        StopFootsteps();
    }

    private void RotatePlayer()
    {
        if (viewCamera == null) return;
        transform.Rotate(Vector3.up, mLookV.x * rotSpeed);
        cameraRot = Mathf.Clamp(cameraRot - mLookV.y * rotSpeed, -75f, 75f);
        viewCamera.localRotation = Quaternion.Euler(cameraRot, 0, 0);
        mLookV = Vector2.zero;
    }

    private void Update()
    {
        if (releaseCursor?.action.WasPressedThisFrame() == true) SetCursorLocked(false);
        if (Cursor.lockState != CursorLockMode.Locked &&
            captureCursor?.action.WasPressedThisFrame() == true) SetCursorLocked(true);

        bool walking = Cursor.lockState == CursorLockMode.Locked;
        if (walking) RotatePlayer();
        else mLookV = Vector2.zero;

        Vector2 input = walking ? Vector2.ClampMagnitude(moveTo, 1) : Vector2.zero;
        Vector3 direction = transform.right * input.x + transform.forward * input.y;
        verticalVelocity = characterController.isGrounded && verticalVelocity < 0
            ? -2f : verticalVelocity + gravity * Time.deltaTime;

        Vector3 previous = transform.position;
        CollisionFlags contact = characterController.Move(
            (direction * speed + Vector3.up * verticalVelocity) * Time.deltaTime);
        if ((contact & CollisionFlags.Above) != 0 && verticalVelocity > 0) verticalVelocity = 0;

        Vector3 displacement = transform.position - previous;
        displacement.y = 0;
        UpdateFootsteps(input, displacement.magnitude);
        UpdateInteraction(walking);
    }

    private void UpdateFootsteps(Vector2 input, float distance)
    {
        if (steps == null || !characterController.isGrounded || input == Vector2.zero || distance < .0001f)
        {
            StopFootsteps();
            return;
        }

        stepDistance += distance;
        if (stepDistance < stepLength) return;
        stepDistance %= stepLength;
        audioS.clip = steps;
        audioS.pitch = Random.Range(.94f, 1.06f);
        audioS.Play();
    }

    private void StopFootsteps()
    {
        stepDistance = stepLength * .6f;
        if (audioS != null && audioS.isPlaying && audioS.clip == steps) audioS.Stop();
    }

    private static void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    internal void SetNearby(lightSwitch item, bool nearby)
    {
        if (nearby) switches.Add(item);
        else switches.Remove(item);
    }

    internal void SetNearby(DepartmentRoofAccess item, bool nearby)
    {
        if (nearby) roofAccesses.Add(item);
        else roofAccesses.Remove(item);
    }

    private void UpdateInteraction(bool walking)
    {
        lightSwitch nearest = null;
        float nearestDistance = float.PositiveInfinity;
        Vector3 origin = viewCamera != null ? viewCamera.position : transform.position + Vector3.up;
        foreach (var item in switches)
        {
            if (item == null || !item.isActiveAndEnabled || !item.CanReach(origin)) continue;
            float distance = (item.transform.position - origin).sqrMagnitude;
            if (distance >= nearestDistance) continue;
            nearest = item;
            nearestDistance = distance;
        }

        DepartmentRoofAccess access = null;
        foreach (var item in roofAccesses)
        {
            if (item == null || !item.isActiveAndEnabled) continue;
            float distance = (item.transform.position - transform.position).sqrMagnitude;
            if (distance >= nearestDistance) continue;
            access = item;
            nearest = null;
            nearestDistance = distance;
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.text = !walking ? "Haz clic para continuar" :
                nearest != null ? lightSwitch.Prompt : access != null ? access.Prompt : "";
            interactionPrompt.enabled = interactionPrompt.text.Length > 0;
        }
        if (!walking || interact?.action.WasPressedThisFrame() != true) return;
        if (nearest != null) nearest.Toggle();
        else if (access != null) MoveToRoofLanding(access.Destination);
    }

    private void MoveToRoofLanding(Vector3 position)
    {
        characterController.enabled = false;
        transform.position = position;
        characterController.enabled = true;
        verticalVelocity = 0;
        StopFootsteps();
        switches.Clear();
        roofAccesses.Clear();
    }
}
