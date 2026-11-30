using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ToxicityUI : MonoBehaviour
{
    [SerializeField] private ToxicityController _toxicityController;
    [SerializeField] private Slider _toxicityBar;
    [SerializeField] private TMP_Text _toxicityPercentage;

    private void UpdateUI(float currentToxinLevel, float toxinTolerance) {
        int percentage = Mathf.RoundToInt((currentToxinLevel / toxinTolerance) * 100);
        _toxicityBar.value = percentage / 100f;
        _toxicityPercentage.text = $"{percentage}%";
    }

    void OnEnable() {
        _toxicityController.OnToxicityChanged += UpdateUI;
    }

    void OnDisable() {
        _toxicityController.OnToxicityChanged -= UpdateUI;
    }

}
