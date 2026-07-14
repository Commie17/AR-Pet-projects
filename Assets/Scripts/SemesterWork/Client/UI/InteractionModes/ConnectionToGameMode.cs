using Mirror;
using SemesterWork.Client;
using SemesterWork.Client.UI;
using SemesterWork.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConnectionToGameMode : InteractionMode
{
    [SerializeField] private Button connectButton;
    [SerializeField] private Button backToMenuButton;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TMP_Text errorText;

    protected override void SubscribeToEvents()
    {
        base.SubscribeToEvents();
        connectButton.onClick.AddListener(Connect);
        backToMenuButton.onClick.AddListener(BackToMenu);
        GameEvents.OnConnected += LoadSetupBoardMode;
        GameEvents.OnConnectionError += OnConnectionError;
    }

    protected override void UnsubscribeFromEvents()
    {
        connectButton.onClick.RemoveListener(Connect);
        backToMenuButton.onClick.RemoveListener(BackToMenu);
        GameEvents.OnConnected -= LoadSetupBoardMode;
        GameEvents.OnConnectionError -= OnConnectionError;
        base.UnsubscribeFromEvents();
    }

    private void BackToMenu()
    {
        UIEventBus.OnStateChange.Invoke(StatesOfInteraction.MainMenu);
    }

    private void Connect()
    {
        var ip = inputField.text;
        
        NetworkManager.singleton.networkAddress = ip;
        NetworkManager.singleton.StartClient();
        
        connectButton.interactable = false;
    }

    private void OnConnectionError(TransportError error, string reason)
    {
        errorText.text = reason;
        connectButton.interactable = true;
    }

    private void LoadSetupBoardMode()
    {
        UIEventBus.OnStateChange.Invoke(StatesOfInteraction.SetupBoard);
    }
}
