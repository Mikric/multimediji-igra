using UnityEngine;
using System.Collections.Generic;

public class LevelGrid : MonoBehaviour
{
    public static LevelGrid Instance {get; private set;}
     [SerializeField] private Transform gridObjectDebugPrefab;
     private GridSystem gridSystem;
    private void Awake() {
          if(Instance != null)
        {
            Debug.LogError("There is more that one LevelGrid" + transform +" - " +Instance);
            Destroy(gameObject);
            return;
        }
        Instance = this;

        gridSystem= new GridSystem(10,10,2f);
        gridSystem.CreateDebugObjects(gridObjectDebugPrefab);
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
    }

    public GridPosition GetGridPosition(Vector3 worldPosition) => gridSystem.GetGridPosition(worldPosition);
    
}
