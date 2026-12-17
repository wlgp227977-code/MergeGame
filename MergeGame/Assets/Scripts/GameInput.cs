using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>게임에서 쓰는 Input System 액션을 코드로 정의한다.</summary>
public class GameInput : MonoBehaviour
{
    public InputAction Point { get; private set; }
    public InputAction Drop { get; private set; }
    public InputAction Restart { get; private set; }
    public InputAction ToggleLoadDebug { get; private set; }
    /// <summary>카메라 위/아래 이동 (#67): 위 화살표 +1, 아래 화살표 -1.</summary>
    public InputAction CameraMove { get; private set; }
    /// <summary>카메라 원위치 (#67).</summary>
    public InputAction CameraReset { get; private set; }
    /// <summary>ESC 메뉴 열기/닫기 (#78).</summary>
    public InputAction Pause { get; private set; }

    void Awake()
    {
        Point = new InputAction("Point", InputActionType.Value, "<Pointer>/position", expectedControlType: "Vector2");
        Drop = new InputAction("Drop", InputActionType.Button, "<Mouse>/leftButton");
        Drop.AddBinding("<Keyboard>/e"); // E키로도 투하 (#131)
        Restart = new InputAction("Restart", InputActionType.Button, "<Keyboard>/r");
        ToggleLoadDebug = new InputAction("ToggleLoadDebug", InputActionType.Button, "<Keyboard>/f1");
        CameraMove = new InputAction("CameraMove", InputActionType.Value, expectedControlType: "Axis");
        CameraMove.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/downArrow")
            .With("Positive", "<Keyboard>/upArrow");
        CameraReset = new InputAction("CameraReset", InputActionType.Button, "<Keyboard>/space");
        Pause = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
    }

    void OnEnable()
    {
        Point.Enable();
        Drop.Enable();
        Restart.Enable();
        ToggleLoadDebug.Enable();
        CameraMove.Enable();
        CameraReset.Enable();
        Pause.Enable();
    }

    void OnDisable()
    {
        Point.Disable();
        Drop.Disable();
        Restart.Disable();
        ToggleLoadDebug.Disable();
        CameraMove.Disable();
        CameraReset.Disable();
        Pause.Disable();
    }

    void OnDestroy()
    {
        Point.Dispose();
        Drop.Dispose();
        Restart.Dispose();
        ToggleLoadDebug.Dispose();
        CameraMove.Dispose();
        CameraReset.Dispose();
        Pause.Dispose();
    }
}
