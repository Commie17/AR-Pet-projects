using System;
using System.Collections;
using Mirror;
using UnityEngine;

public class BoardController : MonoBehaviour
{
    [SerializeField] private RowController[] enemySide;
    [SerializeField] private RowController[] playerSide;

    private void Start()
    {
        StartCoroutine(Fill());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator Fill()
    {
        yield return new WaitUntil(() => NetworkClient.isConnected);
        
        yield return null;
        
        for (int i = 0; i < playerSide.Length; i++)
        {
            enemySide[i].SetIndex(i);
            playerSide[i].SetIndex(i);
        }
    }
    
    public CellController GetEnemyCell(Vector2Int coordinates)
    {
        return enemySide[coordinates.y].GetCell(coordinates.x);
    }

    public CellController GetPlayerCell(Vector2Int coordinates)
    {
        return playerSide[coordinates.y].GetCell(coordinates.x);
    }
    
    
}
