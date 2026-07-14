using System;
using UnityEngine;

public class CellController : MonoBehaviour
{
    [SerializeField] private GameObject vfx;
    [SerializeField] private GameObject missedMark;
    [SerializeField] private Material usualMaterial;
    [SerializeField] private Material inactiveMaterial;
    
    private int _xCoordinate;
    private int _yCoordinate;
    
    private bool _isHitted = false;
    
    private MeshRenderer _meshRenderer;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
    }

    public void ShowVfx()
    {
        vfx.gameObject.SetActive(true);
    }

    public void ShowMissedMark()
    {
        missedMark.gameObject.SetActive(true);
    }

    public void HideMissedMark()
    {
        missedMark.gameObject.SetActive(false);
    }

    public void SetInactive()
    {
        _isHitted = true;
        _meshRenderer.material = inactiveMaterial;
    }

    public bool IsHitted()
    {
        return _isHitted;
    }

    public void SetX(int coordinate)
    {
        _xCoordinate = coordinate;
    }

    public void SetY(int coordinate)
    {
        _yCoordinate = coordinate;
    }

    public Vector2Int GetCoordinates()
    {
        return new Vector2Int(_xCoordinate, _yCoordinate);
    }
}
