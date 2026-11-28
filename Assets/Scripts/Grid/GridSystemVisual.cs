using UnityEngine;
using System.Collections.Generic;

public class GridSystemVisual : MonoBehaviour
{
    [SerializeField] private Transform gridSystemVisualSinglePrefab;
    public static GridSystemVisual Instance {get; private set;}
    private GridSystemVisualSingle[,] gridSystemVisualSingleArray;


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
        gridSystemVisualSingleArray=new GridSystemVisualSingle[LevelGrid.Instance.GetWidth(),LevelGrid.Instance.GetHeight()];
        for(int x=0;x<LevelGrid.Instance.GetWidth();x++)
        {
            for(int z=0;z<LevelGrid.Instance.GetHeight();z++)
            {
                GridPosition gridPosition= new GridPosition(x,z);
                Transform gridSystemVisualSingleTransform =Instantiate(gridSystemVisualSinglePrefab,LevelGrid.Instance.GetWorldPosition(gridPosition),Quaternion.identity);
            gridSystemVisualSingleArray[x,z]=gridSystemVisualSingleTransform.GetComponent<GridSystemVisualSingle>();
            
            }
        }
    }
    public void HideAllGridPosition()
    {
        for(int x=0;x<LevelGrid.Instance.GetWidth();x++)
        {
            for(int z=0;z<LevelGrid.Instance.GetHeight();z++)
            {
               
            gridSystemVisualSingleArray[x,z].Hide();
            
            }
        }
    }
    private void Update()
    {
        UpdateGridVisual();
    }
    public void ShowGridPositionList(List<GridPosition> gridPositionList)
    {
        foreach(GridPosition gridPosition in gridPositionList)
        {
            gridSystemVisualSingleArray[gridPosition.x,gridPosition.z].Show(); 
        }
    }
    private void UpdateGridVisual()
    {
        HideAllGridPosition();
        BaseAction selectedAction=UnitActionSystem.Instance.GetSelectedAction();
        ShowGridPositionList( selectedAction.GetValidActionGridPositionList());
    }
}
