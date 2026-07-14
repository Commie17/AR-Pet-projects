using Mirror;
using SemesterWork.Server;
using SemesterWork.Shared;
using UnityEngine;

public class CustomNetworkManager : NetworkManager
{
    [SerializeField] private ServerMessagesHandler serverMessagesHandler;
    [SerializeField] private ClientMessagersHandler clientMessagesHandler;

    public override void OnStartServer()
    {
        base.OnStartServer();
        serverMessagesHandler.RegisterHandlers();
        Debug.Log("Server started");
    }

    public override void OnServerConnect(NetworkConnectionToClient conn)
    {
        base.OnServerConnect(conn);
        ServerEvents.OnPlayerConnected(conn);
        Debug.Log($"OnServerConnect: {conn}");
    }

    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        ServerEvents.OnPlayerDisconnected?.Invoke(conn);
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        clientMessagesHandler.RegisterHandlers();
        Debug.Log("OnStartClient");
    }

    public override void OnClientConnect()
    {
        base.OnClientConnect();
        GameEvents.OnConnected?.Invoke();
        Debug.Log("OnClientConnect");
    }

    public override void OnClientError(TransportError error, string reason)
    {
        GameEvents.OnConnectionError?.Invoke(error, reason);
    }
    
    public override void OnClientDisconnect()
    {
        clientMessagesHandler.UnregisterHandlers();
        base.OnClientDisconnect();
    }

    public override void OnStopServer()
    {
        serverMessagesHandler.UnregisterHandlers();
        base.OnStopServer();
    }
}
