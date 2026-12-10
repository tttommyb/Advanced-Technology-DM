using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

public class ToxicityCloudService : MonoBehaviour
{
    public static ToxicityCloudService Instance { get; private set; }

    public int CachedToxicityScore { get; private set; } = 0;
    public bool IsAuthenticated { get; private set; } = false;

    public int PendingDelta => _pendingToxicityDelta;

    private int _pendingToxicityDelta = 0;
    private bool _isFlushing = false;

    private const string TOXICITY_KEY = "ToxicityScore";
    private const int MAX_RETRIES = 4;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }


    public async Task<int> LoginAndFetchToxicityAsync(string customPlayerId)
    {
        var loginReq = new LoginWithCustomIDRequest
        {
            CustomId = customPlayerId,
            CreateAccount = true
        };

        var loginResult = await ExecuteWithBackoffAsync<LoginResult>(
            (onSuccess, onError) => PlayFabClientAPI.LoginWithCustomID(loginReq, onSuccess, onError)
        );

        if (loginResult == null) return 0;
        IsAuthenticated = true;

        var dataReq = new GetUserDataRequest { Keys = new List<string> { TOXICITY_KEY } };
        var dataResult = await ExecuteWithBackoffAsync<GetUserDataResult>(
            (onSuccess, onError) => PlayFabClientAPI.GetUserData(dataReq, onSuccess, onError)
        );

        if (dataResult?.Data != null && dataResult.Data.TryGetValue(TOXICITY_KEY, out var record))
        {
            int.TryParse(record.Value, out int parsedScore);
            CachedToxicityScore = Mathf.Clamp(parsedScore, 0, 100);
        }
        else
        {
            CachedToxicityScore = 0;
        }

        Debug.Log($"[Cloud] Logged in as {customPlayerId}. Cached Toxicity: {CachedToxicityScore}");
        return CachedToxicityScore;
    }
    public void RecordToxicEvent(int severityPoints)
    {
        _pendingToxicityDelta += severityPoints;
        CachedToxicityScore = Mathf.Clamp(CachedToxicityScore + severityPoints, 0, 100);
        Debug.Log($"[Cloud Buffer] Buffered +{severityPoints}. Local Score: {CachedToxicityScore} (Pending Sync: {_pendingToxicityDelta})");
    }
    
    public async Task FlushToxicityToCloudAsync()
    {
        if (!IsAuthenticated || _pendingToxicityDelta == 0 || _isFlushing) return;

        _isFlushing = true;
        int deltaBeingSent = _pendingToxicityDelta;
        _pendingToxicityDelta = 0;

        var updateReq = new UpdateUserDataRequest
        {
            Data = new Dictionary<string, string>
            {
                { TOXICITY_KEY, CachedToxicityScore.ToString() }
            }
        };

        var result = await ExecuteWithBackoffAsync<UpdateUserDataResult>(
            (onSuccess, onError) => PlayFabClientAPI.UpdateUserData(updateReq, onSuccess, onError)
        );

        if (result == null)
        {
            _pendingToxicityDelta += deltaBeingSent;
            Debug.LogWarning("[Cloud] Flush failed after retries; delta re-queued.");
        }
        else
        {
            Debug.Log($"[Cloud] Batch sync complete. Saved ToxicityScore = {CachedToxicityScore}");
        }

        _isFlushing = false;
    }

    private async Task<T> ExecuteWithBackoffAsync<T>(Action<Action<T>, Action<PlayFabError>> apiCall) where T : class
    {
        int attempt = 0;
        while (attempt < MAX_RETRIES)
        {
            var tcs = new TaskCompletionSource<(T result, PlayFabError error)>();
            apiCall(
                res => tcs.SetResult((res, null)),
                err => tcs.SetResult((null, err))
            );

            var (result, error) = await tcs.Task;
            if (error == null) return result;

            bool isThrottled = error.HttpCode == 429 || error.HttpCode >= 500;
            if (!isThrottled || attempt == MAX_RETRIES - 1)
            {
                Debug.LogError($"[PlayFab Error] {error.GenerateErrorReport()}");
                return null;
            }

            attempt++;
            int backoffMs = (int)(Math.Pow(2, attempt) * 1000) + UnityEngine.Random.Range(0, 500);
            Debug.LogWarning($"[PlayFab Throttled] Retrying in {backoffMs}ms (Attempt {attempt}/{MAX_RETRIES})...");
            await Task.Delay(backoffMs);
        }
        return null;
    }

    private async void OnApplicationQuit()
    {
        await FlushToxicityToCloudAsync();
    }
}
