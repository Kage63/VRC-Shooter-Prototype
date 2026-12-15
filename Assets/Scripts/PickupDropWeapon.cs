using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

public class PickupDropWeapon : UdonSharpBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private Transform gripTransform; // Reference for proper alignment
    private RaycastShooter raycastShooter;

    private VRCPlayerApi localPlayer;
    private bool isHeld = false;

    void Start()
    {
        raycastShooter = GetComponent<RaycastShooter>();
        if (raycastShooter == null)
        {
            Debug.LogError("RaycastShooter component is missing from the weapon!");
        }

        localPlayer = Networking.LocalPlayer;
        if (localPlayer == null)
        {
            Debug.LogError("Local player reference is null. This script requires a local player to function.");
        }
    }

    public override void OnPickup()
    {
        isHeld = true;
        if (raycastShooter != null)
        {
            raycastShooter.EnableShooting(true); // Enable shooting when held
        }

        // Align weapon with grip
        if (gripTransform != null)
        {
            transform.localPosition = gripTransform.localPosition;
            transform.localRotation = gripTransform.localRotation;
        }
    }

    public override void OnDrop()
    {
        isHeld = false;
        if (raycastShooter != null)
        {
            raycastShooter.EnableShooting(false); // Disable shooting when dropped
        }
    }

    void Update()
    {
        if (isHeld)
        {
            // Retrieve hand position and rotation
            Vector3 handPosition = localPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.RightHand).position;
            Quaternion handRotation = localPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.RightHand).rotation;

            // Align the weapon to the hand using the grip transform
            if (gripTransform != null)
            {
                transform.position = handPosition + handRotation * gripTransform.localPosition;
                transform.rotation = handRotation * gripTransform.localRotation;
            }
            else
            {
                transform.position = handPosition;
                transform.rotation = handRotation;
            }
        }
    }
}
