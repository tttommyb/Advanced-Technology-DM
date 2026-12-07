using UnityEngine;
using UnityEngine.UI;

public class DemoHudController : MonoBehaviour
{
    [SerializeField] private ToxicityMatchmaker _matchmaker;
    [SerializeField] private TMPro.TMP_InputField _playerIdInput;
    [SerializeField] private Button _findMatchBtn;
    [SerializeField] private Button _simulateToxicBtn;
    [SerializeField] private Button _leaveBtn;
    [SerializeField] private TMPro.TMP_Text _statusText;

    private string _state = "Disconnected";

    private void Start()
    {
        _playerIdInput.text = "Player_" + Random.Range(100, 999);

        _findMatchBtn.onClick.AddListener(() =>
        {
            _state = "In Match";
            _matchmaker.FindMatch(_playerIdInput.text.Trim());

            _playerIdInput.gameObject.SetActive(false);
            _findMatchBtn.gameObject.SetActive(false);
        });

        _simulateToxicBtn.onClick.AddListener(() =>
        {
            ToxicityCloudService.Instance.RecordToxicEvent(25);

        });

        _leaveBtn.onClick.AddListener(() =>
        {
            _state = "Disconnected (Synced)";
            _matchmaker.LeaveMatchAndSync();

            _playerIdInput.gameObject.SetActive(true);
            _findMatchBtn.gameObject.SetActive(true);
        });


    }

    private void Update()
    {
        if (ToxicityCloudService.Instance == null) return;

        int score = ToxicityCloudService.Instance.CachedToxicityScore;
        int pending = ToxicityCloudService.Instance.PendingDelta;
        string tier = score <= 25 ? "0 (Chill)" : (score <= 70 ? "1 (Standard)" : "2 (Toxic)");

        _statusText.text =
            $"Status: {_state}\n" +
            $"Cached Toxicity: {score}/100 | Tier: {tier}\n" +
            $"Write Buffer (Unsent): +{pending} pts";

        if (UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            bool isLocked = Cursor.lockState == CursorLockMode.Locked;
            Cursor.lockState = isLocked ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = isLocked;
        }
    }

}