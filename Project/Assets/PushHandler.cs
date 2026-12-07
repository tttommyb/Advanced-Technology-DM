using Fusion;
using UnityEngine;

public class PushHandler : NetworkBehaviour
{
    [SerializeField] private float _pushSpeed = 4f;
    [SerializeField] private int _toxicityPenalty = 20;
    [SerializeField] private float _cooldown = 1.5f;

    private float speed = 0.0f;

    private float _lastPenaltyTime;

    // Called by PlayerPhysicsPush when the player walks into the crate
    public void Push(Vector3 direction)
    {
        if (Object == null) return;

        // Claim authority if we don't have it yet
        if (!Object.HasStateAuthority)
        {
            Object.RequestStateAuthority();
        }

        // Move the transform directly so NetworkTransform syncs it cleanly to all clients
        if (Object.HasStateAuthority)
        {
            transform.position += direction.normalized * _pushSpeed * Runner.DeltaTime;
     
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!Physics.Raycast(transform.position, -transform.up, 10.0f, LayerMask.GetMask("Ground")))
        {
            speed -= 9.81f * Runner.DeltaTime;
            transform.position += new Vector3(0, speed, 0) * Runner.DeltaTime;
        }
    }

    // Detects when the pushed crate collides with another player
    private void OnTriggerEnter(Collider other)
    {
        CheckPlayerHit(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        CheckPlayerHit(collision.gameObject);
    }

    private void CheckPlayerHit(GameObject hitObj)
    {
        if (Object == null || !Object.HasStateAuthority) return;

        var hitPlayer = hitObj.GetComponentInParent<PlayerMovement>();
        if (hitPlayer == null || hitPlayer.HasStateAuthority) return; // Ignore self

        if (Time.time - _lastPenaltyTime < _cooldown) return;

        _lastPenaltyTime = Time.time;
        if (ToxicityCloudService.Instance != null)
        {
            ToxicityCloudService.Instance.RecordToxicEvent(_toxicityPenalty);
        }
    }
}