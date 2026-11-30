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

    private Stage _currentStage = Stage.Stage0;
}
