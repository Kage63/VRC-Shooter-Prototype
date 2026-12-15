using UdonSharp;
using UnityEngine;

public class RaycastShooter : UdonSharpBehaviour
{
    [Header("Raycast Settings")]
    public Transform shootPoint; // The point where the raycast originates
    public float range = 100f;   // The range of the raycast
    public int damage = 10;      // Damage dealt by the raycast

    [Header("Shooting Control")]
    public bool isShootingEnabled = true; // Toggle for enabling/disabling shooting

    [Header("Debug Settings")]
    public bool enableDebug = true; // Toggle debug visualization

    void Update()
    {
        // Fire the raycast when left mouse button is clicked
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            FireRaycast();
        }

        // Debug fire raycast when 'F' is pressed
        if (Input.GetKeyDown(KeyCode.F))
        {
            DebugFireRaycast();
        }
    }

    public void EnableShooting(bool enable)
    {
        isShootingEnabled = enable;
        Debug.Log($"Shooting enabled: {isShootingEnabled}");
    }

    private void FireRaycast()
    {
        if (!isShootingEnabled)
        {
            Debug.Log("Shooting is currently disabled.");
            return; // Prevent firing if shooting is disabled
        }

        Ray ray = new Ray(shootPoint.position, shootPoint.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            Debug.Log($"Hit: {hit.collider.name} on layer {LayerMask.LayerToName(hit.collider.gameObject.layer)}");

            // Apply damage if the object has a Target script
            Target target = hit.collider.GetComponent<Target>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }
        }
        else
        {
            Debug.Log("Missed shot!");
        }
    }

    private void DebugFireRaycast()
    {
        // Draw the ray in the Scene view for visualization
        Debug.DrawRay(shootPoint.position, shootPoint.forward * range, Color.red, 5f);

        // Log debug info
        if (enableDebug)
        {
            Debug.Log($"Debug Ray Origin: {shootPoint.position}, Direction: {shootPoint.forward}, Range: {range}");
        }

        // Perform a raycast for visualization
        Ray ray = new Ray(shootPoint.position, shootPoint.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            Debug.Log($"Debug Hit: {hit.collider.name} at {hit.point}, Layer: {LayerMask.LayerToName(hit.collider.gameObject.layer)}");
        }
        else
        {
            Debug.Log("Debug Ray missed target.");
        }
    }
}

