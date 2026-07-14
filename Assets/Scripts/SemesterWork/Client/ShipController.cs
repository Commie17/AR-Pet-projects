using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;

public class ShipController : MonoBehaviour
{
    [SerializeField] private int decksQuantity;
    
    private List<Vector2Int> _placedCells = new ();
    private int _shipsCollisions = 0;
    
    
    public List<Vector2Int> GetPlacedCells()
    {
        return _placedCells;
    }

    public int GetDecksQuantity()
    {
        return decksQuantity;
    }

    public bool IsEnoughSpace()
    {
        return _shipsCollisions <= 0;
    }

    public bool IsEnoughCells()
    {
        return _placedCells.Count == decksQuantity;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Ships"))
        {
            _shipsCollisions++;
            Debug.Log($"Ships collisions: {_shipsCollisions}");
        }

        if (other.gameObject.layer == LayerMask.NameToLayer("Cells") && !other.CompareTag("EnemyCell") && !other.CompareTag("Ship"))
        {
            var coordinates = other.gameObject.GetComponent<CellController>().GetCoordinates();
            AddPlacedCell(coordinates);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Ships"))
        {
            _shipsCollisions--;
            Debug.Log($"Ships collisions: {_shipsCollisions}");
        }


        if (other.gameObject.layer == LayerMask.NameToLayer("Cells") && !other.CompareTag("EnemyCell") && !other.CompareTag("Ship"))
        {
            var coordinates = other.gameObject.GetComponent<CellController>().GetCoordinates();
            RemovePlacedCell(coordinates);
        }
    }

    private void AddPlacedCell(Vector2Int cell)
    {
        if (!_placedCells.Contains(cell))
        {
            _placedCells.Add(cell);
            Debug.Log($"Added Cell {cell}");
        }
    }

    private void RemovePlacedCell(Vector2Int cell)
    {
        _placedCells.Remove(cell);
        Debug.Log($"Removed Cell {cell}");
    }
}
