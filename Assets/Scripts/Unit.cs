using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Unit : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private Animator unitAnimator;
    private Vector3 targetPosition;
    private GridPosition gridPosition;
    float rotateSpeed = 360f;

    private void Awake()
    {
        targetPosition = transform.position;
    }


    private void Start()
    {
        GridPosition gridPosition= LevelGrid.Instance.GetGridPosition(transform.position);
        LevelGrid.Instance.AddUnitAtGridPosition(gridPosition,this);
    }
    private void Update()
    {   
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed*Time.deltaTime);

        bool IsWalking = (targetPosition - transform.position).sqrMagnitude > 0.0001f;
        unitAnimator.SetBool("IsWalking", IsWalking);

        if (IsWalking)
        {
            Vector3 moveDirection = (targetPosition - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        }
        
        GridPosition newGridPosition = LevelGrid.Instance.GetGridPosition(transform.position);
        if(newGridPosition != gridPosition){
            LevelGrid.Instance.UnitMovedGridPosition(this,gridPosition,newGridPosition);
            gridPosition=newGridPosition;
        }
    }

    public void Move(Vector3 targetPosition)
    {
        this.targetPosition = targetPosition;
    }
}
