using Fusion;
using Photon.Realtime;
using System.Collections.Generic;
using UnityEngine;

public class ToxicityMatchmaker : MonoBehaviour
{
    [SerializeField] private NetworkRunner _runnerPrefab;
    private NetworkRunner _activeRunner;

    // Call this from your UI "Play" button
    public async void FindMatch(string playerId)
    {
        // 1. Login and read cached toxicity (only hits PlayFab once per session)
        if (!ToxicityCloudService.Instance.IsAuthenticated)
        {
            await ToxicityCloudService.Instance.LoginAndFetchToxicityAsync(playerId);
        }

        int score = ToxicityCloudService.Instance.CachedToxicityScore;
        int tier = GetToxicityTier(score);

        // 2. Use short property keys ("t") and integer values to minimize lobby payload size
        var sessionProps = new Dictionary<string, SessionProperty>
        {
            { "t", tier }
        };

        _activeRunner = Instantiate(_runnerPrefab);

        // 3. FillRoom packs sessions tightly; Shared Mode offloads server compute to Photon Cloud
        var sceneManager = GetComponent<NetworkSceneManagerDefault>() ?? gameObject.AddComponent<NetworkSceneManagerDefault>();

        var result = await _activeRunner.StartGame(new StartGameArgs
        {
            GameMode = GameMode.Shared,
            SessionProperties = sessionProps,
            MatchmakingMode = MatchmakingMode.FillRoom,
            PlayerCount = 4,
            SceneManager = sceneManager
        });

        if (result.Ok)
        {
            Debug.Log($"[Fusion] Joined Tier {tier} session (Score: {score}).");
        }
        else
        {
            Debug.LogError($"[Fusion] Matchmaking failed: {result.ShutdownReason}");
        }
    }

    // Call this when leaving a match to flush buffered toxicity changes to PlayFab
    public async void LeaveMatchAndSync()
    {
        await ToxicityCloudService.Instance.FlushToxicityToCloudAsync();

        if (_activeRunner != null)
        {
            await _activeRunner.Shutdown();
            Destroy(_activeRunner.gameObject);
        }
    }

    private int GetToxicityTier(int score)
    {
        if (score <= 25) return 0; // Chill
        if (score <= 70) return 1; // Standard
        return 2;                  // Toxic
    }
}