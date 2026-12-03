using UnityEngine;
//Kinda radundant but maybe we could add more items in the future so we can just add them here
public class QuestItemHandler : MonoBehaviour
{
    private bool _hasQuestItem;

    public void ObtainQuestItem()
    {
        _hasQuestItem = true;
    }

    public void RemoveQuestItem()
    {
        _hasQuestItem = false;
    }

    public bool HasQuestItem()
    {
        return _hasQuestItem;
    }

    private void OnGameStateChanged(GameState.State newState)
    {
        if (newState == GameState.State.Standby) RemoveQuestItem();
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
