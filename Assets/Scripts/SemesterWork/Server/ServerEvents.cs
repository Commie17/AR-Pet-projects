using Mirror;
using SemesterWork.Shared;
using UnityEngine.Events;

namespace SemesterWork.Server
{
    public class ServerEvents
    {
        public static UnityAction<int, int, int> OnPlayerShot;
        
        public static UnityAction<int, TileData[]> OnPlayerSendGrid;
        public static UnityAction<int, ShipsData> OnPlayerSendShips;
        
        public static UnityAction<NetworkConnectionToClient> OnPlayerConnected;
        public static UnityAction<NetworkConnectionToClient> OnPlayerDisconnected;
    }
}