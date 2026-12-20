using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class MoveAction : BaseAction
{
    private List<Vector3> positionList;
    public event EventHandler OnStartMoving;
    public event EventHandler OnStopMoving;
    public delegate void MoveCompleteDelegate();
    private MoveCompleteDelegate onMoveComplete;
    [SerializeField] private float moveSpeed = 4f;

    [SerializeField] private int maxMoveDistance=4;

    float rotateSpeed = 360f;
    private int currentPositionIndex;

    private void Update()
    {
        if (!isActive)
        {
            return;   
        }

        Vector3 targetPosition = positionList[currentPositionIndex];
        Vector3 moveDirection = (targetPosition - transform.position).normalized;

        float rotateSpeed = 10f;
        transform.forward = Vector3.Lerp(transform.forward, moveDirection, Time.deltaTime * rotateSpeed);

        float stoppingDistance = .1f;

        if(Vector3.Distance(transform.position, targetPosition) > stoppingDistance)
        {
            float moveSpeed = 4f;
            transform.position += moveDirection * moveSpeed * Time.deltaTime;
        }
        else
        {
            currentPositionIndex++;
            if (currentPositionIndex >= positionList.Count)
            {
                OnStopMoving?.Invoke(this, EventArgs.Empty);
                ActionComplete();   
            }
            
        }
        // transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed*Time.deltaTime);

        // bool IsWalking = (targetPosition - transform.position).sqrMagnitude > 0.0001f;
        // //unitAnimator.SetBool("IsWalking", IsWalking);

        // if (IsWalking)
        // {
        //     Vector3 moveDirection = (targetPosition - transform.position).normalized;
        //     Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
        //     transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        
        // }
        
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        List<GridPosition> pathGridPositionList = Pathfinding.Instance.FindPath(unit.GetGridPosition(), gridPosition, out int pathLength);

        currentPositionIndex = 0;
        positionList = new List<Vector3>();

        foreach(GridPosition pathGridPosition in pathGridPositionList)
        {
            positionList.Add(LevelGrid.Instance.GetWorldPosition(pathGridPosition));
        }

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

                if (!Pathfinding.Instance.IsWalkableGridPosition(testGridPosition))
                {
                    continue;
                }
                if(!Pathfinding.Instance.HasPath(unitGridPosition, testGridPosition))
                {
                    continue;
                }

                int pathFindingDistanceMultiplier = 10;
                if(Pathfinding.Instance.GetPathLength(unitGridPosition, testGridPosition) > maxMoveDistance * pathFindingDistanceMultiplier)
                {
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
        int targetCountAtGridPosition = unit.GetAction<ShootAction>().GetTargetCountAtPosition(gridPosition);
        return new EnemyAIAction
        {
            gridPosition = gridPosition,
            actionValue = targetCountAtGridPosition*10,
        };
    }
}
