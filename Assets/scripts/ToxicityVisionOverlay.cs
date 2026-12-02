using UnityEngine;
using UnityEngine.UI;

public class ToxicityVisionOverlay : MonoBehaviour
{
    [SerializeField] private Image _visionOverlay;
    [SerializeField] private Material _visionMaterial;
    [SerializeField] private ToxicityController _toxicityController;

    private float _maxRadius = 1f;
    private float _minRadius = 0.18f;

    private Material _runtimeMaterial;

    private void Awake()
    {
        _runtimeMaterial = new Material(_visionMaterial);
        _visionOverlay.material = _runtimeMaterial;
    }

    private void OnToxicityChanged(float toxicityLevel, float toxinTolerance)
    {
        float normalizedToxicity = toxicityLevel / toxinTolerance;

        float radius = Mathf.Lerp(
            _maxRadius,
            _minRadius,
            normalizedToxicity
        );
        
        _runtimeMaterial.SetFloat("_Radius", radius);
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
