using Mirror;
using SemesterWork.Shared;
using UnityEngine;

namespace SemesterWork.Server
{
    public class ServerMessagesHandler : MonoBehaviour
    {
        public void RegisterHandlers()
        {
            NetworkServer.RegisterHandler<ToServer_SendGridMessage>(OnGridReceived);
            NetworkServer.RegisterHandler<ToServer_SendShips>(OnShipsReceived);
            NetworkServer.RegisterHandler<ToServer_PlayerShotMessage>(OnPlayerShotReceived);
        }

        private void OnGridReceived(NetworkConnectionToClient conn, ToServer_SendGridMessage msg)
        {
            ServerEvents.OnPlayerSendGrid?.Invoke(conn.connectionId, msg.tiles);
        }

        private void OnShipsReceived(NetworkConnectionToClient conn, ToServer_SendShips msg)
        {
            ServerEvents.OnPlayerSendShips?.Invoke(conn.connectionId, msg.ships);
        }

        private void OnPlayerShotReceived(NetworkConnectionToClient conn, ToServer_PlayerShotMessage msg)
        {
            ServerEvents.OnPlayerShot?.Invoke(conn.connectionId, msg.x, msg.y);
        }

        public void UnregisterHandlers()
        {
            NetworkServer.UnregisterHandler<ToServer_SendGridMessage>();
            NetworkServer.UnregisterHandler<ToServer_SendShips>();
            NetworkServer.UnregisterHandler<ToServer_PlayerShotMessage>();
        }
    }
}
