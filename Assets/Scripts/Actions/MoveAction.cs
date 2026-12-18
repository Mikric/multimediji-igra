using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class MoveAction : BaseAction
{
    private Vector3 targetPosition;
    public event EventHandler OnStartMoving;
    public event EventHandler OnStopMoving;
    public delegate void MoveCompleteDelegate();
    private MoveCompleteDelegate onMoveComplete;
    [SerializeField] private float moveSpeed = 4f;

    [SerializeField] private int maxMoveDistance=4;

    float rotateSpeed = 360f;
    
 
    protected override void Awake()
    {
        base.Awake();
        targetPosition = transform.position;
    }

    private void Update()
    {
        if (!isActive)
        {
         return;   
        }
         transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed*Time.deltaTime);

        bool IsWalking = (targetPosition - transform.position).sqrMagnitude > 0.0001f;
        //unitAnimator.SetBool("IsWalking", IsWalking);

        if (IsWalking)
        {
            Vector3 moveDirection = (targetPosition - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        
        }
         else
    {
            OnStopMoving?.Invoke(this, EventArgs.Empty);
            ActionComplete();
    }
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        
        this.targetPosition = LevelGrid.Instance.GetWorldPosition(gridPosition);
        OnStartMoving?.Invoke(this, EventArgs.Empty);
        ActionStart(onActionComplete);
    }


    
    public override List<GridPosition> GetValidActionGridPositionList()
    {
       
        List<GridPosition> validGridPositionList= new List<GridPosition>();
        GridPosition unitGridPosition= unit.GetGridPosition();

        for(int x = -maxMoveDistance; x <= maxMoveDistance; x++)
        {
            for(int z=-maxMoveDistance;z<=maxMoveDistance;z++)
            {
                GridPosition offsetGridPosition= new GridPosition(x,z);
                GridPosition testGridPosition= unitGridPosition+ offsetGridPosition;
                if (!LevelGrid.Instance.isValidGridPosition(testGridPosition))
                {
                    continue;
                }
                if (unitGridPosition == testGridPosition)
                {
                    //ista pozicija gde se trenutno unit nalazi
                    continue;
                }
                if(LevelGrid.Instance.HasAnyUnitOnGridPosition(testGridPosition))
                {
                    //grid pozicija je zauzeta
                    continue;
                }
                validGridPositionList.Add(testGridPosition);
                
            }
        }

        return validGridPositionList;
    }
    public override string GetActionName()
    {
        return "Move";
    }
    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        int targetCountAtGridPosition = unit.GetShootAction().GetTargetCountAtPosition(gridPosition);
        return new EnemyAIAction
        {
            gridPosition = gridPosition,
            actionValue = targetCountAtGridPosition*10,
        };
    }
}
