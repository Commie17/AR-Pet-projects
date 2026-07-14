using System.Collections;
using Mirror;
using SemesterWork.Client;
using SemesterWork.Client.UI;
using SemesterWork.Shared;
using UnityEngine;

public class PlayerTurnSwitcher : MonoBehaviour
{
    [SerializeField] private StatesOfInteraction playerTurnState;
    [SerializeField] private StatesOfInteraction enemyTurnState;
    [SerializeField] private ResultMenuMode resultMenuMode;
    
    private void OnEnable()
    {
        GameEvents.OnEnemyTurn += SwitchToEnemyTurn;
        GameEvents.OnPlayerTurn += SwitchToPlayerTurn;
        GameEvents.OnGameResultReceived += OnGameFinished;
    }

    private void OnDisable()
    {
        GameEvents.OnEnemyTurn -= SwitchToEnemyTurn;
        GameEvents.OnPlayerTurn -= SwitchToPlayerTurn;
    }

    private void SwitchToPlayerTurn()
    {
        UIEventBus.OnStateChange?.Invoke(playerTurnState);
    }

    private void SwitchToEnemyTurn()
    {
        UIEventBus.OnStateChange?.Invoke(enemyTurnState);
    }

    private void OnGameFinished(bool won)
    {
        Debug.Log($"OnGameFinished: {won}");
        
        if(won)
            UIEventBus.OnStateChange?.Invoke(StatesOfInteraction.ExitMenu);
        else
        {
            UIEventBus.OnStateChange?.Invoke(StatesOfInteraction.LostExitMenu);
        }
        NetworkManager.singleton.StopClient();
    }

    private IEnumerator SendResultToUI(bool won)
    {
        yield return new WaitForSecondsRealtime(0.1f);
        
        resultMenuMode.SetResult(won);
        NetworkManager.singleton.StopClient();
    }
}
