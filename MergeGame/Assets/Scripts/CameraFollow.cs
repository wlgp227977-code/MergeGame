using UnityEngine;

/// <summary>
/// 카메라 따라가기 (#32): 현재 탑 꼭대기(CURRENT HEIGHT)가 화면 세로 중앙에 오도록 카메라를 부드럽게 옮긴다.
/// 탑이 낮을 때는 시작 위치(토대가 화면 아래에 보이는 위치)보다 내려가지 않는다. 탑이 무너져 낮아지면 따라 내려온다.
/// 투하 위치·NEXT 미리보기처럼 화면에 붙어 있어야 하는 것은 Lift(시작 위치에서 올라간 거리)만큼 함께 올린다.
///
/// 자유 이동 (#67): 방향키 위/아래를 누르는 동안 카메라가 움직이고 떼면 멈춘다. 그동안 자동 따라가기는 멈춘다.
/// 마우스를 화면 위/아래 가장자리에 대고 있어도 같은 방식으로 움직인다 (#131).
/// 스페이스바를 누르면 따라가기 위치로 부드럽게 돌아가고 따라가기를 다시 한다.
/// Lift는 자유 이동과 상관없이 따라가기 위치 기준이다. 화면을 내려 봐도 투하 높이가 탑 안으로 내려가지 않는다.
/// NEXT 미리보기는 ViewLift(실제 카메라가 올라간 거리)를 써서 자유 이동 중에도 화면에 붙어 따라온다 (#111).
/// 다른 LateUpdate가 이번 프레임의 카메라 위치를 읽도록 먼저 실행한다.
/// </summary>
[DefaultExecutionOrder(-100)]
public class CameraFollow : MonoBehaviour
{
    /// <summary>따라가기 위치가 시작 위치에서 올라간 거리 (m). 자유 이동은 반영하지 않는다.</summary>
    public static float Lift { get; private set; }

    /// <summary>실제 카메라가 시작 위치에서 올라간 거리 (m). 자유 이동을 반영한다.</summary>
    public static float ViewLift { get; private set; }

    GameManager game;
    GameInput input;
    float baseY;
    float followY;
    float followVelocity;
    float cameraVelocity;
    bool freeMove;

    public void Init(GameManager owner, GameInput gameInput)
    {
        game = owner;
        input = gameInput;
        baseY = transform.position.y;
        followY = baseY;
        Lift = 0f;
        ViewLift = 0f;
    }

    /// <summary>카메라 중앙이 가야 할 높이 (월드 y).</summary>
    public float TargetY => Mathf.Max(baseY, GameConfig.FoundationTopY + game.Height.Current);

    void LateUpdate()
    {
        if (game == null || game.Height == null) return;

        followY = Mathf.SmoothDamp(followY, TargetY, ref followVelocity, GameConfig.CameraFollowTime);
        Lift = followY - baseY;

        var p = transform.position;
        // ESC 메뉴(#78)가 열려 있으면 카메라 키를 받지 않는다
        bool acceptInput = input != null && !game.IsPaused;
        float move = acceptInput ? input.CameraMove.ReadValue<float>() : 0f;
        if (acceptInput && move == 0f) move = EdgeMove();

        if (acceptInput && input.CameraReset.WasPressedThisFrame())
        {
            freeMove = false;
        }
        else if (move != 0f)
        {
            freeMove = true;
            cameraVelocity = 0f;
            p.y = Mathf.Max(baseY, p.y + move * GameConfig.CameraFreeMoveSpeed * Time.deltaTime);
        }

        if (!freeMove)
            p.y = Mathf.SmoothDamp(p.y, followY, ref cameraVelocity, GameConfig.CameraFollowTime);

        transform.position = p;
        ViewLift = p.y - baseY;
    }

    /// <summary>
    /// 마우스가 화면 위/아래 가장자리에 있으면 방향키처럼 +1/-1 (#131).
    /// 창에 포커스가 없거나 마우스가 화면 밖이면 움직이지 않는다.
    /// </summary>
    float EdgeMove()
    {
        if (!Application.isFocused) return 0f;
        Vector2 pos = input.Point.ReadValue<Vector2>();
        if (pos.x < 0f || pos.x > Screen.width || pos.y < 0f || pos.y > Screen.height) return 0f;

        float zone = Screen.height * GameConfig.CameraEdgeZone;
        if (pos.y >= Screen.height - zone) return 1f;
        if (pos.y <= zone) return -1f;
        return 0f;
    }
}
