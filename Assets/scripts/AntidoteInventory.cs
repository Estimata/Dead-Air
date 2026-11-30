using UnityEngine;
using System;

public class AntidoteInventory : MonoBehaviour
{
    public event Action<int> OnAntidoteChanged;
    private int _max_antidote = 5;
    private int _current_antidote = 1;

    void Start() {
        OnAntidoteChanged?.Invoke(_current_antidote);
    }

    public void AddAntidote() {
        if (_current_antidote < _max_antidote) _current_antidote += 1;
        OnAntidoteChanged?.Invoke(_current_antidote);
        Debug.Log($"Current Antidote: {_current_antidote}");
    }

    public void ConsumeAntidote() {
        if (_current_antidote > 0) _current_antidote -= 1;
        OnAntidoteChanged?.Invoke(_current_antidote);
        Debug.Log($"Current Antidote: {_current_antidote}");
    }

    public bool IsAntidoteFull() {
        return _current_antidote >= _max_antidote;
    }

    public bool HasAntidote() {
        return _current_antidote > 0;
    }
}
