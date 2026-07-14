using System.Collections.Generic;
using Mirror;
using SemesterWork.Server;
using SemesterWork.Shared;
using UnityEngine;

public class GameManagerComponent : MonoBehaviour
{
    private Dictionary<int, TileData[]> _playersFields = new();
    private Dictionary<int, Dictionary<int, int>> _playersShipsHealth = new();

    private NetworkConnectionToClient _player1 = null;
    private NetworkConnectionToClient _player2 = null;

    private int _currentPlayerTurnID;
    private bool _hasWinner = false;

    private void Start()
    {
        NetworkManager.singleton.StartServer();
    }
    
    private void OnEnable()
    {
        ServerEvents.OnPlayerConnected += OnPlayerConnected;
        ServerEvents.OnPlayerDisconnected += HandleDisconnect;
        ServerEvents.OnPlayerSendGrid += HandleGrid;
        ServerEvents.OnPlayerSendShips += HandleShips;
        ServerEvents.OnPlayerShot += HandleShot;
    }

    private void OnDisable()
    {
        ServerEvents.OnPlayerConnected -= OnPlayerConnected;
        ServerEvents.OnPlayerDisconnected -= HandleDisconnect;
        ServerEvents.OnPlayerSendGrid -= HandleGrid;
        ServerEvents.OnPlayerSendShips -= HandleShips;
        ServerEvents.OnPlayerShot -= HandleShot;
    }

    private void OnPlayerConnected(NetworkConnectionToClient conn)
    {
        if (_player1 == null)
        {
            _player1 = conn;
            return;
        }
        
        if (_player2 == null)
        {
            _player2 = conn;
            return;
        }
        
        Debug.LogWarning("Подключился лишний игрок");
        NetworkServer.RemoveConnection(conn.connectionId);
    }

    private void HandleShot(int playerID, int x, int y)
    {
        Debug.Log($"Received shot {playerID} x {x} y {y}: ");
        
        Debug.Log($"Получен выстрел от {playerID} по координатам Х {x} Y {y}");
        
        if (playerID != _currentPlayerTurnID)
            return;
        
        int defenderId = _currentPlayerTurnID == _player1.connectionId ? _player2.connectionId : _player1.connectionId;
        int tileShipId = _playersFields[defenderId][10 * y + x].shipId;

        bool isHit = tileShipId != -1;

        SendPlayerShotTo(NetworkServer.connections[_currentPlayerTurnID], x, y, isHit);
        SendEnemyShotTo(NetworkServer.connections[defenderId], x, y, isHit);
        
        if (isHit)
        {
            _playersShipsHealth[defenderId][tileShipId] -= 1;
            
            if (HasLost(defenderId))
            {
                _hasWinner = true;
                
                SendGameResultTo(NetworkServer.connections[_currentPlayerTurnID], true);
                SendGameResultTo(NetworkServer.connections[defenderId], false);
                
                //NetworkServer.DisconnectAll();
                ClearGame();
                
                return;
            }
            
            SendEnemyTurnTo(NetworkServer.connections[defenderId]);
            SendPlayerTurnTo(NetworkServer.connections[_currentPlayerTurnID]);

            return;
        }
        
        SendEnemyTurnTo(NetworkServer.connections[_currentPlayerTurnID]);
        SendPlayerTurnTo(NetworkServer.connections[defenderId]);
        
        _currentPlayerTurnID = defenderId;
    }

    private bool HasLost(int playerID)
    {
        bool hasWin = true;
        foreach (var ship in _playersShipsHealth[playerID])
        {
            if (ship.Value > 0)
            {
                hasWin = false;
                break;
            }
        }
        
        return hasWin;
    }

    private void HandleGrid(int connID, TileData[] grid)
    {
        _playersFields.Add(connID, grid);
    }

    private void HandleShips(int connId, ShipsData ships)
    {
        _playersShipsHealth.Add(connId, new Dictionary<int, int>());
        
        for (int i = 0; i < ships.shipsId.Length; i++)
        {
            _playersShipsHealth[connId].Add(ships.shipsId[i], ships.shipsDeckQuantity[i]);
        }
        
        if (_playersFields.Count == 2 && _playersShipsHealth.Count == 2)
            StartGame();
    }
    
    private void StartGame()
    {
        _currentPlayerTurnID = _player1.connectionId;
        
        SendPlayerTurnTo(_player1);
        SendEnemyTurnTo(_player2);
    }

    private void HandleDisconnect(NetworkConnectionToClient connId)
    {
        if (_hasWinner)
            return;
        
        SendGameResultTo(_player2 != connId ? _player2 : _player1, true);
        
        //NetworkServer.RemoveConnection(_player2 != connId ? _player2.connectionId : _player1.connectionId);
        
        ClearGame();
    }

    private void SendEnemyShotTo(NetworkConnectionToClient target, int x, int y, bool isHit)
    {
        var message = new ToClient_EnemyShotResultMessage
        {
            isHit = isHit,
            x = x,
            y = y,
        };
        
        target.Send(message);
    }

    private void SendPlayerShotTo(NetworkConnectionToClient target, int x, int y, bool isHit)
    {
        var message = new ToClient_PlayerShotResultMessage
        {
            isHit = isHit,
            x = x,
            y = y,
        };
        
        target.Send(message);
    }

    private void SendEnemyTurnTo(NetworkConnectionToClient target)
    {
        var message = new ToClient_EnemyTurn();
        target.Send(message);
    }

    private void SendPlayerTurnTo(NetworkConnectionToClient target)
    {
        var message = new ToClient_PlayerTurn();
        target.Send(message);
    }

    private void SendGameResultTo(NetworkConnectionToClient target, bool win)
    {
        var message = new ToClient_GameFinalMessage()
        {
            IsWinner = win
        };
        
        target.Send(message);
    }

    private void ClearGame()
    {
        ClearPlayers();
        ClearShips();
        ClearTiles();
    }

    private void ClearShips()
    {
        _playersShipsHealth.Clear();
        _playersFields.Clear();
    }

    private void ClearPlayers()
    {
        _player1 = null;
        _player2 = null;
    }

    private void ClearTiles()
    {
        _playersFields.Clear();
    }
}
