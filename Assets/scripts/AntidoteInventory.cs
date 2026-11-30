using UnityEngine;

public class AntidoteInventory : MonoBehaviour
{
    private int _max_antidote = 5;
    private int _current_antidote = 1;

    public void AddAntidote() {
        if (_current_antidote < _max_antidote) _current_antidote += 1;
        Debug.Log($"Current Antidote: {_current_antidote}");
    }

    public void ConsumeAntidote() {
        if (_current_antidote > 0) _current_antidote -= 1;
        Debug.Log($"Current Antidote: {_current_antidote}");
    }

    public bool IsAntidoteFull() {
        return _current_antidote >= _max_antidote;
    }

    public bool HasAntidote() {
        return _current_antidote > 0;
    }
}
