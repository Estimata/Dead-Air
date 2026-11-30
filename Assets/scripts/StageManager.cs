using UnityEngine;

public class StageManager : MonoBehaviour
{
    private enum Stage
    {
        Stage0,
        Stage1,
        Stage2,
        Stage3,
        Stage4
    }

    [SerializeField] private GameState _gameState;

    private Stage _currentStage = Stage.Stage0;

    public void OnStartGame()
    {
        _currentStage = Stage.Stage1;
        _gameState.SetState(GameState.State.Playing);
        Debug.Log("Game Started. Current Stage: " + _currentStage);
    }
}
