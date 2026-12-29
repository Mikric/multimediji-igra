using UnityEngine;
using UnityEngine.InputSystem;

public class InputMenager : MonoBehaviour
{
    public static InputMenager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more that one InputMenager" + transform + " - " + Instance);
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public Vector2 GetMouseScreenPosition()
    {
        return Mouse.current.position.ReadValue();
    }

    public bool IsMouseButtonDown()
    {
        return Mouse.current.leftButton.wasPressedThisFrame;
    }
    public Vector2 GetCameraMoveVector()
    {
        Vector2 inputMoveDir = Vector2.zero;

        if (Keyboard.current.wKey.isPressed)
        {
            inputMoveDir.y = +1f;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            inputMoveDir.y = -1f;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            inputMoveDir.x = -1f;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            inputMoveDir.x = +1f;
        }
        return inputMoveDir;
    }
    public float GetCameraRotateAmoount()
    {
        float rotateAmount = 0f;
        if (Keyboard.current.qKey.isPressed)
        {
            rotateAmount= -1f;
        }
        if (Keyboard.current.eKey.isPressed)
        {
            rotateAmount= +1f;
        }
        return rotateAmount;
    }
    
}
