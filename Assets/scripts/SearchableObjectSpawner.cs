using UnityEngine;
using UnityEngine.Tilemaps;
using System;
using System.Collections.Generic;

public class SearchableObjectSpawner : MonoBehaviour
{
    public event Action<Searchable> Searched;

    [SerializeField] private GameObject _searchableObjectPrefab;
    [SerializeField] private TilemapPositionProvider _tilemapPositionProvider;

    [SerializeField] private int _emptyObjectAmount = 5;
    [SerializeField] private int _miscObjectAmount = 3;
    [SerializeField] private int _antidoteAmount = 2;

    private List<Vector3> _grassPositions = new();

    void Awake() {
        _grassPositions = _tilemapPositionProvider.GetGrassTilePositions();
    }

    public void SpawnQuestSearchableObject() {
        // Meh, can deal with the unlikely case someday.
        if (!CanGenerateSearchableObjects()) return;

        CreateSearchableObject(Item.QuestItem);
    }
    public void SpawnSearchableObjects() {
        if (!CanGenerateSearchableObjects()) return;

        for (int i = 0; i < _emptyObjectAmount; i++) CreateSearchableObject(Item.None);
        for (int i = 0; i < _miscObjectAmount; i++) CreateSearchableObject(Item.Misc);
        for (int i = 0; i < _antidoteAmount; i++) CreateSearchableObject(Item.Antidote);
    }

    private void CreateSearchableObject(Item item) {
        int index = 0;
        do {
            index = UnityEngine.Random.Range(0, _grassPositions.Count);

        } while (_tilemapPositionProvider.TakenPositions.Contains(_grassPositions[index]));

        _tilemapPositionProvider.TakenPositions.Add(_grassPositions[index]);

        GameObject searchableObject = Instantiate(
            _searchableObjectPrefab, 
            _grassPositions[index], 
            Quaternion.identity,
            transform
        );

        if (searchableObject.TryGetComponent<Searchable>(out var searchable)) {
            searchable.SetItem(item);
            searchable.Searched += () => Searched?.Invoke(searchable);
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
