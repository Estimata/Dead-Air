using UnityEngine;
using UnityEngine.UI;

public class InteractionProgressHandler : MonoBehaviour
{
    [SerializeField] private GameObject _interactionIndicator;
    [SerializeField] private Slider _progressBar;

    [SerializeField] private float _progressDuration = 3f;
    [SerializeField] private bool _resetable = false;
    private float _progress = 0f;
    private bool _isProgressing = false;

    void Update()
    {
        if (!_isProgressing) return;

        if (_progress < _progressDuration)
        {
            _progress += Time.deltaTime;
            _progressBar.value = _progress / _progressDuration;
        } else _interactionIndicator.SetActive(false);
    }

    public void StartProgressing()
    {
        _isProgressing = true;
        _interactionIndicator.SetActive(true);
    }

    public void StopProgressing()
    {
        if (_resetable) {
            _progress = 0f;
            _progressBar.value = 0f;
        }

        _isProgressing = false;
        _interactionIndicator.SetActive(false);
    }

    public void Reset() {
        _progress = 0;
        _progressBar.value = 0f;
        _isProgressing = false;
    }

    public bool IsFinished()
    {
        return (
            _progress >= _progressDuration &&
            _isProgressing
        );
    }
}
