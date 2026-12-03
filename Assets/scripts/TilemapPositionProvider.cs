using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class TilemapPositionProvider : MonoBehaviour
{
    [SerializeField] private Tilemap _grassTilemap;

    public List<Vector3> TakenPositions = new();

    public List<Vector3> GetGrassTilePositions()
    {
        List<Vector3> positions = new();

        foreach (Vector3Int cellPosition in _grassTilemap.cellBounds.allPositionsWithin)
        {
            if (!_grassTilemap.HasTile(cellPosition)) continue;

            positions.Add(_grassTilemap.GetCellCenterWorld(cellPosition));
        }

        return positions;
    }

    private void OnGameStateChanged(GameState.State newState)
    {
        if (newState == GameState.State.Standby)
        {
            TakenPositions.Clear();
        }
    }

    private void OnEnable() {
        GameState.StateChanged += OnGameStateChanged;
    }

    private void OnDisable() {
        GameState.StateChanged -= OnGameStateChanged;
    }
}