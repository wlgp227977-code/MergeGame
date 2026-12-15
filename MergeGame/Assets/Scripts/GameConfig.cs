using UnityEngine;

/// <summary>단계와 무관한 게임 상수: 컨테이너 크기, 드롭·게임오버 타이밍, 경계선 경고, 화면 색.</summary>
public static class GameConfig
{
    // 컨테이너
    public const float ContainerHalfWidth = 3f;
    public const float FloorY = -4.5f;
    public const float WallTopY = 3.2f;
    public const float WallThickness = 0.3f;

    // 드롭
    // [변형 자리] 대포 발사(docs/game-design.md)는 발사 위치·궤적 상수를 여기에 더한다.
    public const float DropY = 3.9f;
    public const float DropCooldown = 0.5f;
    public static readonly Vector2 NextPreviewPos = new Vector2(ContainerHalfWidth + 1.6f, 2.6f);

    // 게임오버
    public const float LimitLineY = 2.6f;
    public const float OverLineGrace = 1f;   // 드롭 직후 판정 제외 시간
    public const float OverLineLimit = 2f;   // 경계선 위 누적 허용 시간

    // 경계선 경고
    public const float WarningBlinkPeriod = 1f; // 붉은 빛 깜빡임 주기(초)
    public const float WarningGlowScale = 1.35f; // 조각 지름 대비 빛 크기
    public static readonly Color WarningColor = new Color(1f, 0.2f, 0.2f, 0.8f);

    // 화면 색 (에디터 셋업에서 카메라·컨테이너에 적용)
    public static readonly Color BackgroundColor = new Color32(0xC8, 0xF0, 0x8F, 0xFF); // 화사한 연두
    public static readonly Color WallColor = new Color32(0xFF, 0xFF, 0xFF, 0xF0);
    public static readonly Color ContainerColor = new Color(1f, 1f, 1f, 0.35f);
    public static readonly Color LimitLineColor = new Color(1f, 0.35f, 0.35f, 0.9f);
}
