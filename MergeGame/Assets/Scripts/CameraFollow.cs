using UnityEngine;

/// <summary>
/// 카메라 따라가기 (#32): 현재 탑 꼭대기(CURRENT HEIGHT)가 화면 세로 중앙에 오도록 카메라를 부드럽게 옮긴다.
/// 탑이 낮을 때는 시작 위치(토대가 화면 아래에 보이는 위치)보다 내려가지 않는다. 탑이 무너져 낮아지면 따라 내려온다.
/// 투하 위치·NEXT 미리보기처럼 화면에 붙어 있어야 하는 것은 Lift(시작 위치에서 올라간 거리)만큼 함께 올린다.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    /// <summary>카메라가 시작 위치에서 올라간 거리 (m).</summary>
    public static float Lift { get; private set; }

    GameManager game;
    float baseY;
    float velocity;

    public void Init(GameManager owner)
    {
        game = owner;
        baseY = transform.position.y;
        Lift = 0f;
    }

    /// <summary>카메라 중앙이 가야 할 높이 (월드 y).</summary>
    public float TargetY => Mathf.Max(baseY, GameConfig.FoundationTopY + game.Height.Current);

    void LateUpdate()
    {
        if (game == null || game.Height == null) return;

        var p = transform.position;
        p.y = Mathf.SmoothDamp(p.y, TargetY, ref velocity, GameConfig.CameraFollowTime);
        transform.position = p;
        Lift = p.y - baseY;
    }
}
