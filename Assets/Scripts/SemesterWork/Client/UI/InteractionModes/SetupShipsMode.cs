using System.Collections;
using Mirror;
using SemesterWork.Client;
using SemesterWork.Client.UI;
using SemesterWork.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SetupShipsMode : InteractionMode
{
    [SerializeField] private InputActionReference shipSelectAction;
    [SerializeField] private ShipsStorage         shipsStorage;
    [SerializeField] private GameObject           gameBoard;
    
    [SerializeField] private Button           rotateShipButton;
    [SerializeField] private Button           confirmShipButton;
    [SerializeField] private Button           continueButton;

    [SerializeField] private TMP_Text         debugText;

    private TileData[] _tileData = new TileData[100];
    private ShipsData _shipsData = new ShipsData();
    private int _shipCounter = 0;
    private GameObject _currentShip = null;
    private ShipController _currentShipController = null;
    Vector2 _touchPosition;

    private void Awake()
    {
        for (int y = 0; y < 10; y++)
        {
            for (int x = 0; x < 10; x++)
                _tileData[10 * y + x] = new TileData(x, y);
        }

        _shipsData.shipsId = new int[10];
        _shipsData.shipsDeckQuantity = new int[10];
    }

    protected override void SubscribeToEvents()
    {
        base.SubscribeToEvents();
        shipSelectAction.action.performed += OnTouch;
        rotateShipButton.onClick.AddListener(RotateCurrent);
        confirmShipButton.onClick.AddListener(ConfirmSetup);
        continueButton.onClick.AddListener(ContinueButton);
    }

    protected override void UnsubscribeFromEvents()
    {
        base.UnsubscribeFromEvents();
        shipSelectAction.action.performed -= OnTouch;
        rotateShipButton.onClick.RemoveAllListeners();
        confirmShipButton.onClick.RemoveAllListeners();
        continueButton.onClick.RemoveAllListeners();
    }

    private void OnTouch(InputAction.CallbackContext context)
    {
        if (_shipCounter == 10 || context.ReadValue<Vector2>().IsPointOverUIObject())
            return;
        
        if (_currentShip == null)
        {
            _currentShip = shipsStorage.GetNextShip();
            _currentShipController = _currentShip.GetComponent<ShipController>();
            _currentShip.SetActive(true);
            _shipCounter++;
            Vector3 boardRotation = gameBoard.transform.eulerAngles;
            _currentShip.transform.rotation = Quaternion.Euler(0, boardRotation.y - 180, 0);
        }
        
        var hit = new RaycastHit();

        
        if (TryGetRaycast(context.ReadValue<Vector2>(), out hit))
        {
            _currentShip.transform.position = hit.collider.gameObject.transform.position;
        }

        StartCoroutine(TrySetActiveSubmitButton());
    }
    
    private bool TryGetRaycast(Vector2 screenPoint, out RaycastHit hit)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPoint);
        
        if(!Physics.Raycast(ray, out hit))
            return false;
        
        if(!hit.collider.gameObject.CompareTag("Cell"))
            return false;
        
        return true;
    }

    private bool CheckSetupPossibility()
    {
        if(!_currentShipController.IsEnoughSpace())
            return false;
        if(!_currentShipController.IsEnoughCells())
            return false;

        return true;
    }

    private IEnumerator TrySetActiveSubmitButton()
    {
        yield return new WaitForFixedUpdate();

        confirmShipButton.interactable = CheckSetupPossibility();
    }

    private void ConfirmSetup()
    {
        if (_shipCounter == 10)
        {
            continueButton.interactable = true;
        }
        
        AddCurrentShip();
        
        _currentShip.transform.parent = gameBoard.transform;
        
        _currentShip = null;
        _currentShipController = null;
        confirmShipButton.interactable = false;
    }

    private void AddCurrentShip()
    {
        _shipsData.shipsId[_shipCounter - 1] = _shipCounter;
        _shipsData.shipsDeckQuantity[_shipCounter - 1] = _currentShipController.GetDecksQuantity();

        foreach (var tile in _currentShipController.GetPlacedCells())
        {
            _tileData[tile.y * 10 + tile.x].shipId = _shipCounter;
            debugText.text = $"Координаты тайла ${tile.x} x {tile.y} y";
        }
    }

    private void RotateCurrent()
    {
        if (_currentShipController != null)
        {
            _currentShip.transform.Rotate(Vector3.up, 90f);
        }
        
        StartCoroutine(TrySetActiveSubmitButton());
    }

    private void ContinueButton()
    {
        var ships = new ToServer_SendShips()
        {
            ships = _shipsData
        };

        var tiles = new ToServer_SendGridMessage()
        {
            tiles = _tileData
        };
        
        NetworkClient.Send(tiles);
        NetworkClient.Send(ships);
        
        UIEventBus.OnStateChange.Invoke(StatesOfInteraction.WaitingForOpponent);
    }
}
