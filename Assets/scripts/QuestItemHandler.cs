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
}
