using Fusion;
using UnityEngine;

public class PlayerPhysicsPush : NetworkBehaviour
{
    public override void FixedUpdateNetwork()
    {
        if (!HasStateAuthority) return;

        // Detect crate directly in front of the player
        Vector3 checkCenter = transform.position + transform.forward * 0.8f + Vector3.up * 0.5f;
        Collider[] hits = Physics.OverlapBox(checkCenter, new Vector3(0.5f, 0.5f, 0.5f), transform.rotation);

        for (int i = 0; i < hits.Length; i++)
        {
            var crate = hits[i].GetComponentInParent<PushHandler>();
            if (crate != null)
            {
                Vector3 flatDir = new Vector3(transform.forward.x, 0f, transform.forward.z);
                if (flatDir.sqrMagnitude > 0.001f)
                {
                    crate.Push(flatDir);
                }
                break;
            }
        }
    }
}