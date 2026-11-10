using UnityEngine;
using Fusion;
public class NetworkSpawner : NetworkBehaviour
{
    [SerializeField] NetworkObject boxPrefab;
    [SerializeField] Vector3 spawnPosition = new Vector3(0, 5, 0);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   public override void Spawned() 
   {
        if (Runner.IsServer) 
        {
            Runner.Spawn(boxPrefab, spawnPosition, Quaternion.identity);
        }
   }
}
