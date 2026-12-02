using UnityEngine;
using Fusion;

public class PushHandler : NetworkBehaviour
{
    [SerializeField] private float _toxicSpeedThreshold = 3.5f;
    [SerializeField] private int _toxicityPenalty = 20;
    [SerializeField] private float _cooldown = 1.5f;

    private float _lastPenaltyTime;

    public void RequestAuthority()
    {
        if (!Object.HasStateAuthority)
        {
            Object.RequestStateAuthority();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Only penalize the local player who currently owns authority over the pushed cube
        if (!Object || !Object.HasStateAuthority) return;

        // Check if the cube hit another player (who has a PlayerMovement component)
        var hitPlayer = collision.gameObject.GetComponent<PlayerMovement>();
        if (hitPlayer == null || hitPlayer.HasStateAuthority) return; // Ignore hitting yourself

        if (Time.time - _lastPenaltyTime < _cooldown) return;

        // If the cube was pushed into another player fast enough, buffer a toxicity penalty
        if (collision.relativeVelocity.magnitude >= _toxicSpeedThreshold)
        {
            _lastPenaltyTime = Time.time;
            ToxicityCloudService.Instance.RecordToxicEvent(_toxicityPenalty);
        }
    }
}