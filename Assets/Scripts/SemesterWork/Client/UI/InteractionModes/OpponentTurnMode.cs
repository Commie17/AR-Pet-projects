using SemesterWork.Shared;
using UnityEngine;

public class OpponentTurnMode : InteractionMode
{
    [SerializeField] private BoardController boardController;

    protected override void SubscribeToEvents()
    {
        base.SubscribeToEvents();
        GameEvents.OnEnemyShotReceived += OnEnemyTurnReceived;
    }

    protected override void UnsubscribeFromEvents()
    {
        GameEvents.OnEnemyShotReceived -= OnEnemyTurnReceived;
        base.UnsubscribeFromEvents();
    }

    private void OnEnemyTurnReceived(int x, int y, bool isHit)
    {
        var coordinates = new Vector2Int(x, y);
        var cell = boardController.GetPlayerCell(coordinates);
        
        if (isHit)
        {
            cell.ShowVfx();
        }
        
        cell.SetInactive();
    }
}
