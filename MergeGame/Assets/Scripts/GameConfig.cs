using UnityEngine;

/// <summary>단계와 무관한 게임 상수: 토대 크기, 투하·게임오버 타이밍, 경계선 경고, 화면 색.</summary>
public static class GameConfig
{
    // 토대 (docs/game-design.md 1장: 넓은 건축 토대, 벽 없음)
    public const float FoundationHalfWidth = 3f;   // 토대 폭 6m = 블록 6개
    public const float FoundationTopY = -4.5f;     // 블록이 놓이는 토대 윗면
    public const float FoundationThickness = 0.5f;
    public const float OutOfBoundsY = -7f;         // 토대 밖으로 떨어진 블록을 지우는 높이 (화면 아래)

    // 투하
    // [변형 자리] 투하 위치·방식(docs/game-design.md 10장, 미정)은 여기에 둔다.
    public const float DropY = 3.9f;
    public const float DropCooldown = 0.5f;
    public static readonly Vector2 NextPreviewPos = new Vector2(FoundationHalfWidth + 1.6f, 2.6f);

    // 게임오버
    public const float LimitLineY = 2.6f;
    public const float OverLineGrace = 1f;   // 드롭 직후 판정 제외 시간
    public const float OverLineLimit = 2f;   // 경계선 위 누적 허용 시간

    // 경계선 경고
    public const float WarningBlinkPeriod = 1f; // 붉은 빛 깜빡임 주기(초)
    public const float WarningGlowScale = 1.35f; // 조각 지름 대비 빛 크기
    public static readonly Color WarningColor = new Color(1f, 0.2f, 0.2f, 0.8f);

    // 화면 색 (에디터 셋업에서 카메라·토대에 적용)
    public static readonly Color BackgroundColor = new Color32(0xC8, 0xF0, 0x8F, 0xFF); // 화사한 연두
    public static readonly Color FoundationColor = new Color32(0x8A, 0x7F, 0x74, 0xFF); // 콘크리트 토대
    public static readonly Color LimitLineColor = new Color(1f, 0.35f, 0.35f, 0.9f);
}
