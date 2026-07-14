using Mirror;
using SemesterWork.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerTurnMode : InteractionMode
{
    [SerializeField] private TMP_Text tooltipText;
    [SerializeField] private Button confirmButton;
    [SerializeField] private InputActionReference touchInput;

    private Vector2 _lastTouchPosition;
    private CellController _selectedCell;
    private bool _isReadyForShot;


    protected override void OnEnable()
    {
        base.OnEnable();
        _isReadyForShot = true;
        SetTooltipText("Наш ход, целься и стреляй");
    }

    protected override void SubscribeToEvents()
    {
        base.SubscribeToEvents();
        touchInput.action.performed += OnTouchPerformed;
        touchInput.action.canceled += OnTouchFinished;
        GameEvents.OnPlayerShotReceived += OnPlayerTurnReceived;
        //confirmButton.onClick.AddListener(OnFireButtonClicked);
    }

    protected override void UnsubscribeFromEvents()
    {
        touchInput.action.performed -= OnTouchPerformed;
        touchInput.action.canceled -= OnTouchFinished;
        GameEvents.OnPlayerShotReceived -= OnPlayerTurnReceived;
        //confirmButton.onClick.RemoveAllListeners();
        base.UnsubscribeFromEvents();
    }

    private void OnPlayerTurnReceived(int x, int y, bool isHit)
    {
        if (isHit)
        {
            _isReadyForShot = true;
            _selectedCell.ShowVfx();
            _selectedCell = null;
            
            SetTooltipText("Есть пробитие! Готовь новый выстрел");
        }
    }

    private void OnTouchPerformed(InputAction.CallbackContext ctx)
    {
        _lastTouchPosition = ctx.ReadValue<Vector2>();
    }

    private void OnTouchFinished(InputAction.CallbackContext ctx)
    {
        if (!_isReadyForShot)
            return;
        
        var hit = new RaycastHit();

        if (!TryGetRaycast(_lastTouchPosition, out hit))
            return;
        
        if (_selectedCell != null)
                _selectedCell.HideMissedMark();
            
        _selectedCell = hit.collider.GetComponent<CellController>();

        if (_selectedCell.IsHitted())
        {
            _selectedCell = null;
            return;
        }
            
        _selectedCell.ShowMissedMark();
    }
    
    private bool TryGetRaycast(Vector2 screenPoint, out RaycastHit hit)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPoint);
        
        if(!Physics.Raycast(ray, out hit))
            return false;
        
        if(!hit.collider.gameObject.CompareTag("EnemyCell"))
            return false;
        
        return true;
    }

    public void OnFireButtonClicked()
    {
        Debug.Log("КНОПКА");

        if (_selectedCell == null || _selectedCell.IsHitted())
            return;
        
        _selectedCell.HideMissedMark();
        _selectedCell.SetInactive();
        
        Debug.Log("Деактивирована клетка");

        var message = new ToServer_PlayerShotMessage()
        {
            x = _selectedCell.GetCoordinates().x,
            y = _selectedCell.GetCoordinates().y
        };
        
        NetworkClient.Send(message);
        
        Debug.Log("Сообщение отправлено");
        
        SetTooltipText("Выстрел!!! Ждём попадания");
        
        _isReadyForShot = false;
    }

    private void SetTooltipText(string tooltipText)
    {
        this.tooltipText.text = tooltipText;
    }
}
