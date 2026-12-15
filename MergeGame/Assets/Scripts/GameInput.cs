using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>게임에서 쓰는 Input System 액션을 코드로 정의한다.</summary>
public class GameInput : MonoBehaviour
{
    public InputAction Point { get; private set; }
    public InputAction Drop { get; private set; }
    public InputAction Restart { get; private set; }
    public InputAction ToggleLoadDebug { get; private set; }

    void Awake()
    {
        Point = new InputAction("Point", InputActionType.Value, "<Pointer>/position", expectedControlType: "Vector2");
        Drop = new InputAction("Drop", InputActionType.Button, "<Mouse>/leftButton");
        Restart = new InputAction("Restart", InputActionType.Button, "<Keyboard>/r");
        ToggleLoadDebug = new InputAction("ToggleLoadDebug", InputActionType.Button, "<Keyboard>/f1");
    }

    void OnEnable()
    {
        Point.Enable();
        Drop.Enable();
        Restart.Enable();
        ToggleLoadDebug.Enable();
    }

    void OnDisable()
    {
        Point.Disable();
        Drop.Disable();
        Restart.Disable();
        ToggleLoadDebug.Disable();
    }

    void OnDestroy()
    {
        Point.Dispose();
        Drop.Dispose();
        Restart.Dispose();
        ToggleLoadDebug.Dispose();
    }
}
