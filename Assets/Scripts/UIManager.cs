using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private CoinsCollector _coinsCollector;
    [SerializeField] private HealthSystem _healthSystem;
    [SerializeField] private TextMeshProUGUI _coinsText;
    [SerializeField] private GameObject _defeatPanel;
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private string _menuSceneName = "MainMenu";
    [SerializeField] private string _gamePlaySceneName = "SampleScene";
   
    void Start()
    {
        _defeatPanel.SetActive(false);

        _coinsCollector.CoinsAmountChanged += OnCoinsAmontChanged;
        _healthSystem.PlayerDie += OnPlayerDie;
        GameManager.Instance.TimeScaleChanged += OnPauseWindowEnable;
    }

    private void OnDisable()
    {
        _coinsCollector.CoinsAmountChanged -= OnCoinsAmontChanged;
        _healthSystem.PlayerDie -= OnPlayerDie;
        GameManager.Instance.TimeScaleChanged -= OnPauseWindowEnable;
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
        _coinsText.text = currentCoinsAmount.ToString();
    }

    private void UpdateUI()
    {
        _defeatPanel.SetActive(true);
    }

    public void OnToMenuButton()
    {
        GameManager.Instance.LoadScene(_menuSceneName);
    }

    public void OnRepeatButton()
    {
        GameManager.Instance.LoadScene(_gamePlaySceneName);
    }

    public void OnPauseWindowEnable(bool enable)
    {
        _pausePanel.SetActive(enable);
    }
}
