using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject _startGamePanel;
    [SerializeField] private GameObject _winPanel;
    [SerializeField] private GameObject _losePanel;

    public bool HasWon = false;
    void OnGameStateChanged(GameState.State newState)
    {
        if (newState == GameState.State.Playing)
        {
            DeactivedAll();
        } else if (newState == GameState.State.Standby)
        {
            DeactivedAll();
            _startGamePanel.SetActive(true);
        } else if (newState == GameState.State.Win)
        {
            DeactivedAll();
            _winPanel.SetActive(true);
        } else if (newState == GameState.State.Lose)
        {
            DeactivedAll();
            _losePanel.SetActive(true);
        }

    }

    private void DeactivedAll()
    {
        _startGamePanel.SetActive(false);
        _winPanel.SetActive(false);
        _losePanel.SetActive(false);
    }

    void OnEnable()
    {
        GameState.StateChanged += OnGameStateChanged;
    }

    void OnDisable()
    {
        GameState.StateChanged -= OnGameStateChanged;
    }

}
