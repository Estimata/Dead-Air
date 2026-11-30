using UnityEngine;

public class ToxicityController : MonoBehaviour
{
    float _toxinTolerance = 1000;
    float _currentToxinLevel = 0;
    float _toxinExposureRate = 1;
    float _toxinImunityDuration = 5;
    float _toxinImunityTimer = 0;
    bool _isToxicExposureActive = false;

    void Update() {
        if (_toxinImunityTimer > 0) _toxinImunityTimer -= Time.deltaTime;

        if (_isToxicExposureActive && _toxinImunityTimer <= 0) {
            _currentToxinLevel += _toxinExposureRate * Time.deltaTime;
            if (_currentToxinLevel >= _toxinTolerance) {
                Debug.Log("Player has died from toxic exposure.");
                // Handle player death due to toxicity here.
            }
        }
    }

    public void StartToxicity(float exposureRate) {
        _isToxicExposureActive = true;
        _toxinExposureRate = exposureRate;
    }

    public void StopToxicity() {
        _isToxicExposureActive = false;
    }

    public void NeutralizeToxicity()
    {
        _currentToxinLevel = 0;
        _toxinImunityTimer = _toxinImunityDuration;
    }

    public int GetToxicityPercentage() {
        return Mathf.RoundToInt((_currentToxinLevel / _toxinTolerance) * 100);
    }

}
