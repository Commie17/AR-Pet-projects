using Mirror;
using UnityEngine.Events;

namespace SemesterWork.Shared
{
    public static class GameEvents
    {
        public static UnityAction<int, int, bool> OnEnemyShotReceived;
        public static UnityAction<int, int, bool> OnPlayerShotReceived;
        
        public static UnityAction OnPlayerTurn;
        public static UnityAction OnEnemyTurn;

        public static UnityAction<bool> OnGameResultReceived;
        public static UnityAction OnGameStart;
        
        public static UnityAction OnConnected;
        public static UnityAction<TransportError, string> OnConnectionError;
    }
}