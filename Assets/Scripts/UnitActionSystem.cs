using UnityEngine;
using UnityEngine.InputSystem;
using System;
using UnityEngine.EventSystems;

public class UnitActionSystem : MonoBehaviour
{
    public static UnitActionSystem Instance {get; private set;}
    public event EventHandler OnSelectedUnitChanged;
    public event EventHandler OnSelectedActionChanged;
    public event EventHandler<bool> onBusyChanged;
    public event EventHandler onActionStarted;

    [SerializeField] private Unit selectedUnit;
    [SerializeField] private LayerMask unitLayerMask;

    private BaseAction selectedAction;
    private bool isBusy;


    private void Awake()
    {
        if(Instance != null)
        {
            Debug.LogError("There is more that one UnitActionSystem" + transform +" - " +Instance);
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        SetSelectedUnit(selectedUnit);
    }

    private void Update()
    {
        if (isBusy)
        {
            return;
        }
        if (!TurnSystem.Instance.IsPlayerTurn())
        {
            return;
        }
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
       
        if(TryHandleMovementSelection()){return;}

        HandleSeelectedAction();
    }
    private void HandleSeelectedAction()
    {
         if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            GridPosition mouseGridPosition=LevelGrid.Instance.GetGridPosition(MouseWorld.GetPosition());


            if (selectedAction.isValidActionGridPosition(mouseGridPosition))
            {
                if (selectedUnit.TryToSpendActionPointsToTakeAction(selectedAction))
                {
                    SetBusy();
                    selectedAction.TakeAction(mouseGridPosition,ClearBusy);   
                    onActionStarted?.Invoke(this,EventArgs.Empty);
                }
                   
            }
           
        }
    }

    private void SetBusy()
    {
        isBusy=true;
        onBusyChanged?.Invoke(this,isBusy);
    }
    private void ClearBusy()
    {
        isBusy=false;
         onBusyChanged?.Invoke(this,isBusy);
    }

    private bool TryHandleMovementSelection()
    {
        if (InputMenager.Instance.IsMouseButtonDown()){
        Ray ray = Camera.main.ScreenPointToRay(InputMenager.Instance.GetMouseScreenPosition());
        if (Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue, unitLayerMask))
        {
            if(raycastHit.transform.TryGetComponent<Unit>(out Unit unit))
            {
                    if (unit == selectedUnit)
                    {
                        return false;
                    }
                    if (unit.IsEnemy())
                    {
                        return false;
                    }
                SetSelectedUnit(unit);
                return true;
            }
        }
    }
        return false;
    }
    
    private void SetSelectedUnit(Unit unit)
    {
        selectedUnit = unit;
        SetSelectedAction(unit.GetAction<MoveAction>());
        OnSelectedUnitChanged?.Invoke(this, EventArgs.Empty);
    }

    public Unit GetSelectedUnit()
    {
        return selectedUnit;
    }
    public void SetSelectedAction(BaseAction baseAction)
    {
        selectedAction=baseAction;

        OnSelectedActionChanged?.Invoke(this, EventArgs.Empty);
    }
    public BaseAction GetSelectedAction()
    {
        return selectedAction;
    }
}
