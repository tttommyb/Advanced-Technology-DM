using Fusion;
using UnityEngine;

public class PlayerPhysicsPush : NetworkBehaviour
{
    [SerializeField] private float pushForce = 5f;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        // Ensure we hit a valid non-kinematic Rigidbody (like our Crate)
        if (body == null || body.isKinematic) return;

        // Don't push objects under our feet
        if (hit.moveDirection.y < -0.3f) return;

        // Check for NetworkObject on the crate
        NetworkObject crateNetObj = body.GetComponent<NetworkObject>();
        if (crateNetObj != null)
        {
            // If the local player doesn't have State Authority over the box, take ownership
            if (!crateNetObj.HasStateAuthority)
            {
                crateNetObj.RequestStateAuthority();
            }
        }

        // Calculate push direction horizontal to the ground
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

        // Apply force to the crate
        body.AddForce(pushDir * pushForce, ForceMode.Impulse);
    }
}