using Fusion;
using Photon.Realtime;
using System.Collections.Generic;
using UnityEngine;

public class ToxicityMatchmaker : MonoBehaviour
{
    [SerializeField] private NetworkRunner _runnerPrefab;
    private NetworkRunner _activeRunner;

    public async void FindMatch(string playerId)
    {
        if (!ToxicityCloudService.Instance.IsAuthenticated)
        {
            await ToxicityCloudService.Instance.LoginAndFetchToxicityAsync(playerId);
        }

        int score = ToxicityCloudService.Instance.CachedToxicityScore;
        int tier = GetToxicityTier(score);

        var sessionProps = new Dictionary<string, SessionProperty>
        {
            { "t", tier }
        };

        _activeRunner = Instantiate(_runnerPrefab);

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
