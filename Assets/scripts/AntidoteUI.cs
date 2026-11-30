using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AntidoteUI : MonoBehaviour
{
    [SerializeField] private AntidoteInventory _antidoteInventory;
    [SerializeField] private TMP_Text _antidoteCountText;

    void UpdateUI(int currentAntidote) {
        _antidoteCountText.text = currentAntidote.ToString();
    }

    void OnEnable() {
        _antidoteInventory.OnAntidoteChanged += UpdateUI;
    }

    void OnDisable() {
        _antidoteInventory.OnAntidoteChanged -= UpdateUI;
    }
}
