using UnityEngine;

public class ToxicityEffect : MonoBehaviour
{
    [SerializeField] private ToxicityController _toxicityController;
    [SerializeField] private PlayerController _playerController;

    private void OnToxicityChanged(float toxicityLevel, float toxinTolerance)
    {
        float normalizedToxicity = toxicityLevel / toxinTolerance;

        float debuffedSpeed = Mathf.Lerp(
            1.0f,
            0.5f,
            normalizedToxicity
        );
        
        _playerController.MultiplySpeed(debuffedSpeed);
    }

    void OnEnable()
    {
        _toxicityController.ToxicityChanged += OnToxicityChanged;
    }

    void OnDisable()
    {
        _toxicityController.ToxicityChanged -= OnToxicityChanged;
    }
}
