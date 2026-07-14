using System.Runtime.InteropServices;
using Mirror;

namespace SemesterWork.Shared
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ToClient_EnemyShotResultMessage : NetworkMessage
    {
        public int x;
        public int y;

        public bool isHit;
    }
    
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ToClient_PlayerShotResultMessage : NetworkMessage
    {
        public int x;
        public int y;

        public bool isHit;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ToServer_PlayerShotMessage : NetworkMessage
    {
        public int x;
        public int y;
    }

    public struct ToClient_PlayerTurn : NetworkMessage {}
    public struct ToClient_EnemyTurn : NetworkMessage {}

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ToClient_GameFinalMessage : NetworkMessage
    {
        public bool IsWinner;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ToServer_SendGridMessage : NetworkMessage
    {
        public TileData[] tiles;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ToServer_SendShips : NetworkMessage
    {
        public ShipsData ships;
    }
    
    public struct ToClient_StartGame : NetworkMessage {}
}