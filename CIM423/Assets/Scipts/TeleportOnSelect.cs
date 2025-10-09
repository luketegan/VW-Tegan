using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable))]
public class TeleportOnSelect : MonoBehaviour
{
    public UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation.TeleportationProvider provider;

    public Transform destination;

    XRSimpleInteractable interactable;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
    }

    void OnEnable()  { interactable.selectEntered.AddListener(OnSelect); }
    void OnDisable() { interactable.selectEntered.RemoveListener(OnSelect); }

    void OnSelect(SelectEnterEventArgs _)
    {
        if (!provider || !destination) return;

        var req = new UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation.TeleportRequest
        {
            destinationPosition = destination.position,
            destinationRotation = Quaternion.LookRotation(destination.forward, Vector3.up),
            requestTime = Time.time
        };
        provider.QueueTeleportRequest(req);
    }
}
