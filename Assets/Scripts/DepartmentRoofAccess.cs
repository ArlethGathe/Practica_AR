using UnityEngine;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public sealed class DepartmentRoofAccess : MonoBehaviour
{
    [SerializeField] private Vector3 destination;
    [SerializeField] private string prompt;

    public Vector3 Destination => destination;
    public string Prompt => prompt;

    public void Configure(Vector3 landing, string message)
    {
        destination = landing;
        prompt = message;
    }

    private void OnTriggerEnter(Collider other) => SetNearby(other, true);
    private void OnTriggerStay(Collider other) => SetNearby(other, true);
    private void OnTriggerExit(Collider other) => SetNearby(other, false);

    private void SetNearby(Collider other, bool nearby)
    {
        if (other.TryGetComponent<Script_Moves>(out var player))
            player.SetNearby(this, nearby);
    }
}
