using UnityEngine;
using System.Collections.Generic;
using System;

public class LevelGrid : MonoBehaviour
{
    public static LevelGrid Instance {get; private set;}
    [SerializeField] private Transform gridObjectDebugPrefab;
    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private float cellSize;
    public event EventHandler OnAnyMovedGridPosition;
    private GridSystem<GridObject> gridSystem;
    private void Awake() {
        
        if(Instance != null)
        {
            Debug.LogError("There is more that one LevelGrid" + transform +" - " +Instance);
            Destroy(gameObject);
            return;
        }
        Instance = this;

        gridSystem= new GridSystem<GridObject>(width,height,cellSize, 
            (GridSystem<GridObject> g, GridPosition gridPosition) => new GridObject(g, gridPosition));
        //gridSystem.CreateDebugObjects(gridObjectDebugPrefab);
    }

    private void Start()
    {
        Pathfinding.Instance.Setup(width, height, cellSize);
    }

    public void AddUnitAtGridPosition(GridPosition gridPosition,Unit unit)
    {
        GridObject gridObject=gridSystem.GetGridObject(gridPosition);
        gridObject.AddUnit(unit);
    }

     public List<Unit> GetUnitListAtGridPosition(GridPosition gridPosition)
    {
         GridObject gridObject=gridSystem.GetGridObject(gridPosition);
         return gridObject.GetUnitList();
    }
    public void RemoveUnitAtGridPosition(GridPosition gridPosition,Unit unit)
    {
        GridObject gridObject=gridSystem.GetGridObject(gridPosition);
        gridObject.RemoveUnit(unit);
    }
    public void UnitMovedGridPosition(Unit unit, GridPosition fromGridPosition,GridPosition toGridPosition)
    {
        RemoveUnitAtGridPosition(fromGridPosition,unit);

        AddUnitAtGridPosition(toGridPosition,unit);
        OnAnyMovedGridPosition?.Invoke(this, EventArgs.Empty);
    }

    public GridPosition GetGridPosition(Vector3 worldPosition) => gridSystem.GetGridPosition(worldPosition);
    
    public Vector3 GetWorldPosition(GridPosition gridPosition) => gridSystem.GetWorldPosition(gridPosition);
    public bool isValidGridPosition(GridPosition gridPosition) =>gridSystem.isValidGridPosition(gridPosition);

    public int GetWidth() =>gridSystem.GetWidth();
    public int GetHeight() =>gridSystem.GetHeight();


    public bool HasAnyUnitOnGridPosition(GridPosition gridPosition)
    {
        GridObject gridObject=gridSystem.GetGridObject(gridPosition);
        return gridObject.HasAnyUnit();
    }
    public Unit GetUnitAtGridPosition(GridPosition gridPosition)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        return gridObject.GetUnit();
    }
    public Door GetDoorAtGridPosition(GridPosition gridPosition)
    {
        GridObject gridObject =gridSystem.GetGridObject(gridPosition);
        return gridObject.GetDoor();
    }
    public void SetDoorAtGridPosition(GridPosition gridPosition, Door door)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        gridObject.SetDoor(door);
    }
}
