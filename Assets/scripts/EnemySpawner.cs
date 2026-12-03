using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private TilemapPositionProvider _tilemapPositionProvider;
    [SerializeField] private Transform _player;

    private List<Vector3> _grassPositions = new();
    private int _spawnedEnemyCount = 5;
    private float _mimimumDistance = 20.0f;

    void Awake() {
        _grassPositions = _tilemapPositionProvider.GetGrassTilePositions();
    }

    public void SpawnEnemies()
    {
        for (int i = 0; i < _spawnedEnemyCount; i++) CreateEnemy();
    }

    private void CreateEnemy()
    {
        int index = 0;
        do {
            index = UnityEngine.Random.Range(0, _grassPositions.Count);

        } while (Vector3.Distance(_grassPositions[index], _player.position) < _mimimumDistance);

        GameObject enemy = Instantiate(
            _enemyPrefab,
            _grassPositions[index],
            Quaternion.identity,
            transform
        );

        if (enemy.TryGetComponent<EnemyController>(out var enemyController))
        {
            enemyController.SetTarget(_player);
        }
    }

    public void ChaseModeActivated()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject enemy = transform.GetChild(i).gameObject;

            if (enemy.TryGetComponent<EnemyController>(out var enemyController))
            {
                enemyController.SetEnemyMode(EnemyController.EnemyMode.AlwaysChase);
            }
        }
    }
}
