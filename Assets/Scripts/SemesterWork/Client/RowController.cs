using System.Collections.Generic;
using UnityEngine;

public class RowController : MonoBehaviour
{
    private readonly List<CellController> _cells = new ();

    private void Start()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            var cell = transform.GetChild(i).gameObject.GetComponent<CellController>();
            cell.SetX(i);
            _cells.Add(cell);
        }
    }

    public void SetIndex(int index)
    {
        foreach (var cell in _cells)
        {
            cell.SetY(index);
        }
    }

    public CellController GetCell(int x)
    {
        return _cells[x];
    }
}
