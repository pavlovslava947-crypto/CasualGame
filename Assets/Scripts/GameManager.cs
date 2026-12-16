using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event Action<bool> TimeScaleChanged;
    [SerializeField] private TileMover _mover;
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private HealthSystem _healthSystem;
    [SerializeField] private float _currentTileSpeed = 5f;
    [SerializeField] private float _tileMultiplier = 1.2f;

    private bool _isPauseEnable;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }

        Instance = this;
    }

    private void Start()
    {
        if(_playerController && _healthSystem != null)
        {
            _playerController.EscKeyPerformed += OnEscKey;
            _healthSystem.PlayerDie += OnPlayerDie;
        }

        Time.timeScale = 1;
    }

    private void OnDisable()
    {
        if (_playerController && _healthSystem != null)
        {
            _playerController.EscKeyPerformed -= OnEscKey;
            _healthSystem.PlayerDie -= OnPlayerDie;
        }
    }

    public float IncreaseTileSpeed()
    {
       float newSpeed = _currentTileSpeed *= _tileMultiplier;

        _currentTileSpeed = newSpeed;

        return newSpeed;
    }

    public float GetCurrentTileSpeed()
    {
        return _currentTileSpeed;
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadSceneAsync(sceneName);
    }

    private void OnEscKey()
    {
        _isPauseEnable = !_isPauseEnable;

        TimeScaleChanged?.Invoke(_isPauseEnable);

        if (_isPauseEnable)
            Time.timeScale = 0;
        else
            Time.timeScale = 1;
    }

    private void OnPlayerDie()
    {
        Time.timeScale = 0;
    }

    public void OnExitButton()
    {
        Application.Quit();
    }

    public void SaveCoins(int amount)
    {
        PlayerPrefs.SetInt("Coins", amount);
        PlayerPrefs.Save();
    }

    public int GetCoins()
    {
        int currentCoinsValue = PlayerPrefs.GetInt("Coins", 0);

        return currentCoinsValue;
    }
}
