using UnityEngine;

public class ToxicityEffect : MonoBehaviour
{
    [SerializeField] private ToxicityController _toxicityController;
    [SerializeField] private PlayerController _playerController;

    private float _normalSpeed;

    private void Awake()
    {
        _normalSpeed = _playerController.Speed;
    }

    private void OnToxicityChanged(float toxicityLevel, float toxinTolerance)
    {
        float normalizedToxicity = toxicityLevel / toxinTolerance;

        float newSpeed = Mathf.Lerp(
            _normalSpeed,
            _normalSpeed * 0.5f,
            normalizedToxicity
        );
        
        _playerController.Speed = newSpeed;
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
