using UnityEngine;

public class ShipsStorage : MonoBehaviour
{
    [Header("Списки кораблей по палубам")]
    [SerializeField] private GameObject[] fourDeckShips;
    [SerializeField] private GameObject[] threeDeckShips;
    [SerializeField] private GameObject[] twoDeckShips;
    [SerializeField] private GameObject[] oneDeckShips;
    
    private int _currentFourIndex = 0;
    private int _currentThreeIndex = 0;
    private int _currentTwoIndex = 0;
    private int _currentOneIndex = 0;
    
    private int _currentDeckIndex = 0;


    public GameObject GetNextShip()
    {
        if (_currentFourIndex < fourDeckShips.Length)
        {
            _currentDeckIndex = 4;
            GameObject ship = fourDeckShips[_currentFourIndex];
            _currentFourIndex++;
            return ship;
        }
        
        if (_currentThreeIndex < threeDeckShips.Length)
        {
            _currentDeckIndex = 3;
            GameObject ship = threeDeckShips[_currentThreeIndex];
            _currentThreeIndex++;
            return ship;
        }
        
        if (_currentTwoIndex < twoDeckShips.Length)
        {
            _currentDeckIndex = 2;
            GameObject ship = twoDeckShips[_currentTwoIndex];
            _currentTwoIndex++;
            return ship;
        }
        
        if (_currentOneIndex < oneDeckShips.Length)
        {
            _currentDeckIndex = 1;
            GameObject ship = oneDeckShips[_currentOneIndex];
            _currentOneIndex++;
            return ship;
        }
        
        Debug.LogWarning("Все корабли из ShipsStorage уже выданы!");
        return null;
    }

    public int GetCurrentShipDecksQuantity()
    {
        return _currentDeckIndex;
    }

    public void ResetStorage()
    {
        _currentFourIndex = 0;
        _currentThreeIndex = 0;
        _currentTwoIndex = 0;
        _currentOneIndex = 0;
    }
}
