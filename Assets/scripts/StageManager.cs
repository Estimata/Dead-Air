using UnityEngine;

public class StageManager : MonoBehaviour
{
    public enum Stage
    {
        Stage0,
        Stage1,
        Stage2,
        Stage3,
        Stage4
    }

    [SerializeField] private GameState _gameState;
    [SerializeField] private SearchableObjectSpawner _searchableObjectSpawner;

    public static Stage CurrentStage = Stage.Stage0;

    private int _seachedCounter = 0;

    public void OnStartGame()
    {
        CurrentStage = Stage.Stage1;
        _gameState.SetState(GameState.State.Playing);
        _searchableObjectSpawner.SpawnSearchableObjects();
        PopupManager.Instance.ShowPopup(
            "Stage 1\n\n" +
            "Eksplorasi dan cari sesuatu yang berguna di area sekitar\n" +
            "WASD untuk bergerak, klik kiri Mouse untuk berinteraksi dengan objek"
        );
    }

    private void OnSearchableSearched(Searchable searchable) {
        _seachedCounter++;

        if (CurrentStage == Stage.Stage1 && _seachedCounter >= 5) {
            CurrentStage = Stage.Stage2;
            PopupManager.Instance.ShowPopup(
                "Stage 2\n\n" +
                "Kamu berjalan tanpa arah tidak tahu apa yang sedang terjadi\n" +
                "Kamu mulai merasa ada yang aneh dengan udara di sekitar, sepertinya ada yang dengan udara sekitar\n" +
                "Cepat cari jalan keluar!\n"

            );
        }
    }

    void OnEnable()
    {
        _searchableObjectSpawner.Searched += OnSearchableSearched;
    }

    void OnDisable()
    {
        _searchableObjectSpawner.Searched -= OnSearchableSearched;
    }
}
