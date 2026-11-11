using Fusion;
using UnityEngine;

public class PlayerPhysicsPush : NetworkBehaviour
{
    [SerializeField] private float pushForce = 5f;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (!HasStateAuthority) return;
        var box = hit.collider.gameObject.GetComponent<PushHandler>();
        if (box == null) return;

        if (!box.Object.HasStateAuthority) 
        {
            box.RequestAuthority();
            return;
        }

        if(hit.rigidbody != null) 
        {
            hit.rigidbody.AddForce(hit.moveDirection * 5f, ForceMode.Impulse);
        }
    }

}