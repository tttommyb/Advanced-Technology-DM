using System.Linq;
using Fusion;
using UnityEngine;

public class PlayerSpawner : SimulationBehaviour, IPlayerJoined
{
    public GameObject PlayerPrefab;
    public GameObject CratePrefab; 

    void IPlayerJoined.PlayerJoined(PlayerRef player)
    {
        if (player == Runner.LocalPlayer)
        {
            Runner.Spawn(PlayerPrefab, new Vector3(0, 1, 0), Quaternion.identity);

            if (Runner.ActivePlayers.Count() == 1 && CratePrefab != null)
            {
                Runner.Spawn(CratePrefab, new Vector3(0, 0.6f, 3), Quaternion.identity);
            }
        }
    }
}
