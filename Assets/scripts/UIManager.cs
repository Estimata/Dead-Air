using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject _StartGamePanel;
    void OnGameStateChanged(GameState.State newState)
    {
        if (newState == GameState.State.Playing)
        {
            _StartGamePanel.SetActive(false);
        }
        else if (newState == GameState.State.Standby)
        {
            _StartGamePanel.SetActive(true);
        }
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
