using UnityEngine;
using System;

public class AntidoteInventory : MonoBehaviour
{
    public event Action<int> AntidoteChanged;
    private int _max_antidote = 5;
    private int _current_antidote = 0;

    void Start() {
        AntidoteChanged?.Invoke(_current_antidote);
    }

    public void AddAntidote() {
        if (_current_antidote < _max_antidote) _current_antidote += 1;
        AntidoteChanged?.Invoke(_current_antidote);
    }

    public void ConsumeAntidote() {
        if (_current_antidote > 0) _current_antidote -= 1;
        AntidoteChanged?.Invoke(_current_antidote);
    }

    public bool IsAntidoteFull() {
        return _current_antidote >= _max_antidote;
    }

    public bool HasAntidote() {
        return _current_antidote > 0;
    }

    private void OnGameStateChanged(GameState.State newState)
    {
        if (newState == GameState.State.Standby)
        {
            _current_antidote = 0;
            AntidoteChanged?.Invoke(_current_antidote);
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
