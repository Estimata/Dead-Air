using UnityEngine;

public class AntidoteHandler : MonoBehaviour
{
    private int max_antidote = 5;
    private int current_antidote = 0;

    public void AddAntidote() {
        if (current_antidote < max_antidote) current_antidote += 1;
    }

    public void ConsumeAntidote() {
        if (current_antidote > 0) current_antidote -= 1;
    }

    public bool IsAntidoteFull() {
        return current_antidote >= max_antidote;
    }
}
