using System.Linq;
using Fusion;
using UnityEngine;

public class PlayerSpawner : SimulationBehaviour, IPlayerJoined
{
    public GameObject PlayerPrefab;
    public GameObject CratePrefab; // Drag Crate.prefab here in the Inspector!

    void IPlayerJoined.PlayerJoined(PlayerRef player)
    {
        if (player == Runner.LocalPlayer)
        {
            // Spawn the local player
            Runner.Spawn(PlayerPrefab, new Vector3(0, 1, 0), Quaternion.identity);

            // If we are the first player in this room, spawn the shared physics cube
            if (Runner.ActivePlayers.Count() == 1 && CratePrefab != null)
            {
                Runner.Spawn(CratePrefab, new Vector3(0, 0.6f, 3), Quaternion.identity);
            }
        }
    }
}