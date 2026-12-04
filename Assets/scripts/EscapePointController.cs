using UnityEngine;
using System;
using System.Collections.Generic;

public class EscapePointController : MonoBehaviour, IInteractable
{
    public event Action Escaped;
    public event Action EscapePointFound;

    [SerializeField] private InteractionProgressHandler _progressHandler;
    [SerializeField] private TilemapPositionProvider _tilemapPositionProvider;

    private List<Vector3> _grassPositions = new();

    private bool _isInteractedWith = false;
    private bool _escapePointFound = false;

    void Awake() {
        _grassPositions = _tilemapPositionProvider.GetGrassTilePositions();
    }

    void Start() {
        PutEscapePointRandomly();
    }

    void Update()
    {
        if (_isInteractedWith) return;
        if (_progressHandler.IsFinished()) Escape();
    }

    public void Interact(GameObject interactor)
    {
        if (StageManager.CurrentStage == StageManager.Stage.Stage1) return;
        
        if (!_escapePointFound) {
            _escapePointFound = true;
            EscapePointFound?.Invoke();
        }
        
        if (interactor.TryGetComponent<QuestItemHandler>(out var questItemHandler)) {
            if (!questItemHandler.HasQuestItem()) {
                NotificationManager.Instance.CreateNotification("Kamu tidak memiliki Quest Item untuk membuka jalan keluar");
                return;
            }
        }

        if (!_isInteractedWith) _progressHandler.StartProgressing();
    }

    public void StopInteraction(GameObject interactor)
    {
        _progressHandler.StopProgressing();
    }

    private void PutEscapePointRandomly()
    {
        int index = 0;
        do {
            index = UnityEngine.Random.Range(0, _grassPositions.Count);
            transform.position = _grassPositions[index];

        } while (_tilemapPositionProvider.TakenPositions.Contains(transform.position));
    
        _tilemapPositionProvider.TakenPositions.Add(_grassPositions[index]);
    }

    private void Escape()
    {
        _isInteractedWith = true;
        _progressHandler.Reset();
        Escaped?.Invoke();
    }

    private void OnGameStateChanged(GameState.State newState)
    {
        if (newState == GameState.State.Standby)
        {
            _escapePointFound = false;
            _isInteractedWith = false;
            PutEscapePointRandomly();
        }
    }

    private void OnEnable() {
        GameState.StateChanged += OnGameStateChanged;
    }

    private void OnDisable() {
        GameState.StateChanged -= OnGameStateChanged;
    }
}
