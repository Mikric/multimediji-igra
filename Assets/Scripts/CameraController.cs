using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class CameraController : MonoBehaviour
{
    private const float MIN_FOLLOW_Y_OFFSET = 2f;
    private const float MAX_FOLLOW_Y_OFFSET = 12f;
    
    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private CinemachineFollow follow;

   [SerializeField] private float minWidth = 5f;
    [SerializeField] private float maxWidth = 40f;

    [SerializeField] private CinemachineFollowZoom _followZoom;

    private float targetFollowY;

    private void Start()
    {
        targetFollowY = follow.FollowOffset.y;
    }
    private void Update()
    {
        HandleMovement();
        HandleRotation();
        HandleZoom();
    }
    private void HandleMovement()
    {
        Vector3 inputMoveDir = Vector3.zero;

        if (Keyboard.current.wKey.isPressed)
        {
            inputMoveDir.z = +1f;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            inputMoveDir.z = -1f;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            inputMoveDir.x = -1f;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            inputMoveDir.x = +1f;
        }
        float moveSpeed=10f;
        Vector3 moveVector=transform.forward*inputMoveDir.z +transform.right* inputMoveDir.x;
        transform.position += moveVector*moveSpeed*Time.deltaTime;
    }
     private void HandleRotation()
     {
        Vector3 rotationVector=new Vector3(0,0,0);
         if (Keyboard.current.qKey.isPressed)
        {
            rotationVector.y= +1f;
        }
         if (Keyboard.current.eKey.isPressed)
        {
            rotationVector.y= -1f;
        }
        float rotationSpeed=100f;
        transform.eulerAngles +=rotationVector* rotationSpeed* Time.deltaTime;
     }
   private void HandleZoom()
{
  if (Mouse.current == null) return;

    float scroll = Mouse.current.scroll.ReadValue().y;

    if (scroll > 0) _followZoom.Width -= 1;
    else if (scroll < 0) _followZoom.Width += 1;

    _followZoom.Width = Mathf.Clamp(_followZoom.Width, minWidth, maxWidth);
}
}
