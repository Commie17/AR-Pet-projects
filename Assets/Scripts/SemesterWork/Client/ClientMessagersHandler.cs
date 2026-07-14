using UnityEngine;
using Mirror;
using SemesterWork.Shared;

public class ClientMessagersHandler : MonoBehaviour
{
    public void RegisterHandlers()
    {
        NetworkClient.RegisterHandler<ToClient_PlayerShotResultMessage>(OnPlayerShotResult);
        NetworkClient.RegisterHandler<ToClient_EnemyShotResultMessage>(OnEnemyShotResult);
        NetworkClient.RegisterHandler<ToClient_EnemyTurn>(OnEnemyTurnReceived);
        NetworkClient.RegisterHandler<ToClient_GameFinalMessage>(OnGameFinalReceived);
        NetworkClient.RegisterHandler<ToClient_PlayerTurn>(OnPlayerTurnReceived);
        NetworkClient.RegisterHandler<ToClient_StartGame>(OnGameStartingReceived);
    }
    
    private void OnPlayerShotResult(ToClient_PlayerShotResultMessage msg)
    {
        Debug.Log($"[Сеть: Клиент] Результат нашего выстрела в ({msg.x}, {msg.y}). Попадание: {msg.isHit}");
        
        GameEvents.OnPlayerShotReceived?.Invoke(msg.x, msg.y, msg.isHit);
    }
    
    private void OnEnemyShotResult(ToClient_EnemyShotResultMessage msg)
    {
        Debug.Log($"[Сеть: Клиент] Враг выстрелил в наше поле в ({msg.x}, {msg.y}). Попадание: {msg.isHit}");
        
        GameEvents.OnEnemyShotReceived?.Invoke(msg.x, msg.y, msg.isHit);
    }
    
    private void OnPlayerTurnReceived(ToClient_PlayerTurn msg)
    {
        Debug.Log("[Сеть: Клиент] Наступил наш ход. Включаем интерфейс атаки.");
        
        GameEvents.OnPlayerTurn?.Invoke();
    }
    
    private void OnEnemyTurnReceived(ToClient_EnemyTurn msg)
    {
        Debug.Log("[Сеть: Клиент] Ход перешел к сопернику. Блокируем интерфейс.");
        
        GameEvents.OnEnemyTurn?.Invoke();
    }

    private void OnGameFinalReceived(ToClient_GameFinalMessage msg)
    {
        Debug.Log("[Сеть: Клиент] Результат игры получен");
        GameEvents.OnGameResultReceived?.Invoke(msg.IsWinner);
    }

    private void OnGameStartingReceived(ToClient_StartGame msg)
    {
        GameEvents.OnGameStart?.Invoke();
    }

    public void UnregisterHandlers()
    {
        NetworkClient.UnregisterHandler<ToClient_PlayerShotResultMessage>();
        NetworkClient.UnregisterHandler<ToClient_EnemyShotResultMessage>();
        NetworkClient.UnregisterHandler<ToClient_PlayerTurn>();
        NetworkClient.UnregisterHandler<ToClient_EnemyTurn>();
        NetworkClient.UnregisterHandler<ToClient_GameFinalMessage>();
        NetworkClient.UnregisterHandler<ToClient_StartGame>();

    }
}
