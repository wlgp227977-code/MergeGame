using UnityEngine;

/// <summary>단계와 무관한 게임 상수: 토대 크기, 투하·게임오버 타이밍, 경계선 경고, 화면 색.</summary>
public static class GameConfig
{
    // 토대 (docs/game-design.md 1장: 넓은 건축 토대, 벽 없음)
    public const float FoundationHalfWidth = 3f;   // 토대 폭 6m = 블록 6개
    public const float FoundationTopY = -4.5f;     // 블록이 놓이는 토대 윗면
    public const float FoundationThickness = 0.5f;
    public const float OutOfBoundsY = -7f;         // 토대 밖으로 떨어진 블록을 지우는 높이 (화면 아래)
    public const float FoundationCenterX = 0f;      // 머지 결과 위치 2순위 거리 기준

    // 머지 (docs/game-design.md 4장)
    public const float MergeFaceGap = 0.08f;        // 면 사이 틈이 이 이하이면 맞닿음으로 본다
    public const float MergeMinFaceOverlap = 0.3f;  // 맞닿은 면이 이만큼 이상 겹쳐야 면 인접 (모서리만 닿으면 제외)
    public const float MergeMaxAngle = 15f;         // 두 블록 방향 차이가 이 이하일 때만 면 인접
    public const float MergeTieEpsilon = 0.05f;     // 결과 위치 비교에서 같은 높이·거리로 보는 오차

    // 하중 (docs/game-design.md 5장)
    public const float SupportContactDepth = 0.25f; // 접촉점이 블록 중심보다 이만큼 아래여야 지지로 본다 (옆면 접촉 제외)
    public const float LoadEpsilon = 0.001f;        // 지지 한계와 같은 하중은 초과가 아니다

    // 균열·파괴 (docs/game-design.md 6장)
    public const float CrackStageInterval = 1f; // 0초 첫 균열, 1초 확대, 2초 심각
    public const float CrackBreakTime = 3f;     // 하중 초과 3초 뒤 파괴
    public const float CrackRecoveryDelay = 0.25f; // 하중이 이만큼 계속 한계 아래여야 균열 회복 (튕김·흔들림으로 접촉이 잠깐 끊기는 경우 제외)
    public const int DebrisCount = 9;
    public const float DebrisSpeed = 4f;
    public const float DebrisLifetime = 0.7f;
    public static readonly Color CrackColor = new Color(0.15f, 0.1f, 0.08f, 0.9f);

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
