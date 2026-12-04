using UnityEngine;
using System;

public class ToxicityController : MonoBehaviour
{
    public event Action<float, float> ToxicityChanged;
    public event Action Dead;
    float _toxinTolerance = 1000;
    float _currentToxinLevel = 0;
    float _toxinExposureRate = 1;
    float _toxinImunityDuration = 5;
    float _toxinImunityTimer = 0;
    bool _isToxicExposureActive = false;

    void Start() {
        ToxicityChanged?.Invoke(_currentToxinLevel, _toxinTolerance);
    }
    
    void Update() {
        if (_toxinImunityTimer > 0) _toxinImunityTimer -= Time.deltaTime;

        if (_isToxicExposureActive && _toxinImunityTimer <= 0) {
            _currentToxinLevel += _toxinExposureRate * Time.deltaTime;
            ToxicityChanged?.Invoke(_currentToxinLevel, _toxinTolerance);

            if (_currentToxinLevel > _toxinTolerance) Dead?.Invoke();
        }
    }

    public void StartToxicity(float exposureRate) {
        _isToxicExposureActive = true;
        _toxinExposureRate = exposureRate;
    }

    public void StopToxicity() {
        _isToxicExposureActive = false;
    }

    public void IncreaseToxinLevel(float exposureRate) {
        _currentToxinLevel += exposureRate * Time.deltaTime; 
        ToxicityChanged?.Invoke(_currentToxinLevel, _toxinTolerance);
    }
    
    public void NeutralizeToxicity()
    {
        _currentToxinLevel = 0;
        _toxinImunityTimer = _toxinImunityDuration;
        ToxicityChanged?.Invoke(_currentToxinLevel, _toxinTolerance);
    }

    public void MultiplyToxinExposureRate(float amount) {
        _toxinExposureRate *= amount;
    }

    private void OnGameStateChanged(GameState.State newState)
    {
        if (
            newState == GameState.State.Playing &&
            StageManager.CurrentStage != StageManager.Stage.Stage1
        ) _isToxicExposureActive = true;
        else if (
            newState == GameState.State.Standby || 
            newState == GameState.State.Stopped || 
            newState == GameState.State.Win || 
            newState == GameState.State.Lose
        ) {
            StopToxicity();
           if (newState == GameState.State.Standby) {
                _currentToxinLevel = 0f;
                ToxicityChanged?.Invoke(_currentToxinLevel, _toxinTolerance);
           }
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
