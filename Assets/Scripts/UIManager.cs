using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private CoinsCollector _coinsCollector;
    [SerializeField] private HealthSystem _healthSystem;
    [SerializeField] private TextMeshProUGUI _coinsText;
    [SerializeField] private TextMeshProUGUI _generalCoinsText;
    [SerializeField] private TextMeshProUGUI _playerScoreText;
    [SerializeField] private GameObject _defeatPanel;
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private string _menuSceneName = "MainMenu";
    [SerializeField] private string _gamePlaySceneName = "SampleScene";

    private int _currentCostValue;

    void Start()
    {
        if (_defeatPanel != null && _coinsCollector != null && _healthSystem != null && GameManager.Instance != null)
        {
            _defeatPanel.SetActive(false);

            _coinsCollector.CoinsAmountChanged += OnCoinsAmontChanged;
            _healthSystem.PlayerDie += OnPlayerDie;
            GameManager.Instance.TimeScaleChanged += OnPauseWindowEnable;
        }

        UpdateUI(0);
    }

    private void OnDisable()
    {
        if (_coinsCollector != null && _healthSystem != null && GameManager.Instance != null)
        {
            _coinsCollector.CoinsAmountChanged -= OnCoinsAmontChanged;
            _healthSystem.PlayerDie -= OnPlayerDie;
            GameManager.Instance.TimeScaleChanged -= OnPauseWindowEnable;
        }
    }


    private void OnCoinsAmontChanged(int currentCoinsAmount)
    {
        UpdateUI(currentCoinsAmount);
    }

    private void OnPlayerDie()
    {
        UpdateUI();
    }

    private void UpdateUI(int currentCoinsAmount)
    {
        if (_coinsText != null) _coinsText.text = currentCoinsAmount.ToString();
        if (_playerScoreText != null) _playerScoreText.text = "Время: " + Time.time.ToString("F1");
        if (_generalCoinsText != null) _generalCoinsText.text = GameManager.Instance.GetCoins().ToString();

        _currentCostValue = currentCoinsAmount;
    }

    private void UpdateUI()
    {
        if (_defeatPanel != null) _defeatPanel.SetActive(true);
    }

    public void OnToMenuButton()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveCoins(_currentCostValue);
            GameManager.Instance.LoadScene(_menuSceneName);
        }
    }

    public void OnRepeatButton()
    {
        if (GameManager.Instance != null) GameManager.Instance.LoadScene(_gamePlaySceneName);
    }

    public void OnPauseWindowEnable(bool enable)
    {
        if (_pausePanel != null) _pausePanel.SetActive(enable);
    }
}
