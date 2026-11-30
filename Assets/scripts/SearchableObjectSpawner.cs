using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class SearchableObjectSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _searchableObjectPrefab;
    [SerializeField] private Tilemap _grassTiles;

    [SerializeField] private int _emptyObjectAmount = 5;
    [SerializeField] private int _miscObjectAmount = 3;
    [SerializeField] private int _antidoteAmount = 2;

    private List<Vector3> _grassPositions = new();
    private List<Vector3> _takenPositions = new();

    void Awake() {
        AddGrassTilePositions();
    }

    void Start() {
        SpawnSearchableObjects();
    }

    public void SpawnQuestSearchableObject() {
        // Meh, can deal with the unlikely case someday.
        if (!CanGenerateSearchableObjects()) return;

        CreateSearchableObject(Item.QuestItem);
    }
    public void SpawnSearchableObjects() {
        if (!CanGenerateSearchableObjects()) return;

        _takenPositions.Clear();

        for (int i = 0; i < _emptyObjectAmount; i++) CreateSearchableObject(Item.None);
        for (int i = 0; i < _miscObjectAmount; i++) CreateSearchableObject(Item.Misc);
        for (int i = 0; i < _antidoteAmount; i++) CreateSearchableObject(Item.Antidote);
    }

    private void CreateSearchableObject(Item item) {
        int index = 0;
        do {
            index = Random.Range(0, _grassPositions.Count);

        } while (_takenPositions.Contains(_grassPositions[index]));

        _takenPositions.Add(_grassPositions[index]);

        GameObject searchableObject = Instantiate(
            _searchableObjectPrefab, 
            _grassPositions[index], 
            Quaternion.identity,
            transform
        );

        searchableObject.GetComponent<Searchable>().SetItem(item);
    }

    private void AddGrassTilePositions() {
        BoundsInt bounds = _grassTiles.cellBounds;

        foreach (Vector3Int position in bounds.allPositionsWithin) {
            Vector3 grassPosition = _grassTiles.GetCellCenterWorld(position);
            _grassPositions.Add(grassPosition);
        }
    }

    private bool CanGenerateSearchableObjects() {
        return _grassPositions.Count > 0 &&
            _grassPositions.Count >=
            _emptyObjectAmount +
            _miscObjectAmount +
            _antidoteAmount + 1;
            // +1 is QuestItem
    }
}
