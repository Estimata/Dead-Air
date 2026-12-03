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
    [SerializeField] private EnemySpawner _enemySpawner;
    [SerializeField] private EscapePointController _escapePointController;
    [SerializeField] private ToxicityController _toxicityController;

    public static Stage CurrentStage = Stage.Stage0;

    private int _seachedCounter = 0;

    public void OnStartGame()
    {
        CurrentStage = Stage.Stage1;
        _gameState.SetState(GameState.State.Playing);
        _searchableObjectSpawner.SpawnSearchableObjects();
        PopupManager.Instance.ShowPopup(
            "WASD untuk bergerak\n" +
            "Shift untuk lari\n" +
            "Klik kiri untuk berinteraksi\n" +
            "Spasi untuk mengkonsumsi antidote"
        );
        PopupManager.Instance.ShowPopup(
            "Stage 1\n\n" +
            "Eksplorasi dan cari sesuatu yang berguna di area sekitar"
        );
    }

    private void OnSearchableSearched(Searchable searchable) {
        _seachedCounter++;

        if (CurrentStage == Stage.Stage1 && _seachedCounter >= 5) {
            CurrentStage = Stage.Stage2;
            _toxicityController.StartToxicity(2.0f);
            PopupManager.Instance.ShowPopup("Cepat cari jalan keluar!");
            PopupManager.Instance.ShowPopup(
                "Stage 2\n\n" +
                "Kamu berjalan tanpa arah tidak tahu apa yang sedang terjadi\n" +
                "Kamu mulai merasa ada yang aneh dengan udara di sekitar"
            );
        }

        if (CurrentStage == Stage.Stage3 && searchable.IsHeldQuestItem()) {
            CurrentStage = Stage.Stage4;
            _enemySpawner.ChaseModeActivated();
            _toxicityController.StartToxicity(3.0f);
            PopupManager.Instance.ShowPopup("Makluk aneh itu terus mengejarmu, berhati-hatilah!");
            PopupManager.Instance.ShowPopup(
                "Stage 4\n\n" +
                "Kamu berhasil menemukan barang yang berguna untuk membuka jalan keluar\n" +
                "Cepat kembali dan keluar dari sini!"
            );
        }
    }

    private void OnEscapePointFound() {
        if (CurrentStage == Stage.Stage2) {
            CurrentStage = Stage.Stage3;
            _searchableObjectSpawner.SpawnQuestSearchableObject();
            _enemySpawner.SpawnEnemies();
            _toxicityController.StartToxicity(4.5f);
            PopupManager.Instance.ShowPopup(
                "Hati-hati, ada makluk aneh!\n" +
                "Tapi sepertinya dia tidak mengejar jika kamu tidak mendekatinya"
            );
            PopupManager.Instance.ShowPopup(
                "Stage 3\n\n" +
                "Kamu berhasil menemukan jalan keluar dari area beracun\n" +
                "Tapi jalan keluar ini tidak bisa digunakan\n" +
                "Pasti ada barang yang bisa membantu!"
            );
        }
    }

    private void OnEscaped() {
        _seachedCounter = 0;
        _gameState.SetState(GameState.State.Win);
    }
    private void OnDead() {
        _seachedCounter = 0;
        _gameState.SetState(GameState.State.Lose);
    
    }
    void OnEnable()
    {
        _toxicityController.Dead += OnDead;
        _searchableObjectSpawner.Searched += OnSearchableSearched;
        _escapePointController.EscapePointFound += OnEscapePointFound;
        _escapePointController.Escaped += OnEscaped;
    }

    void OnDisable()
    {
        _toxicityController.Dead -= OnDead;
        _searchableObjectSpawner.Searched -= OnSearchableSearched;
        _escapePointController.EscapePointFound -= OnEscapePointFound;
        _escapePointController.Escaped -= OnEscaped;
    }
}
