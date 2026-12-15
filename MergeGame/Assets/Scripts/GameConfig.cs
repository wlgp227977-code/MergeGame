using UnityEngine;

/// <summary>단계와 무관한 게임 상수: 컨테이너 크기, 드롭·게임오버 타이밍, 경계선 경고, 화면 색.</summary>
public static class GameConfig
{
    // 컨테이너
    public const float ContainerHalfWidth = 3f;
    public const float FloorY = -4.5f;
    public const float WallTopY = 3.2f;
    public const float WallThickness = 0.3f;

    // 대포 발사 (화면 좌측 하단, 버킷과 떨어진 위치)
    public static readonly Vector2 CannonPos = new Vector2(-7.2f, -3.9f);
    public const float BarrelLength = 1.1f;      // 포신 길이 = 포구까지 거리
    public const float BarrelWidth = 0.45f;
    public const float CannonBaseRadius = 0.55f;
    public static readonly Color CannonColor = new Color32(0x4A, 0x5A, 0x63, 0xFF);
    public const float LaunchApexY = 4.6f;       // 어느 각도로 쏘든 이 높이에서 최고점 (화면 위 끝 5 안쪽)
    public const float AimMinAngle = 20f;        // 조준 각도 범위(도, 수평 기준)
    public const float AimMaxAngle = 85f;
    public const float DropCooldown = 0.5f;      // 발사 후 다음 대포알 장전까지
    public const float OutOfBoundsY = -7f;       // 이 아래로 떨어진 대포알은 제거
    public static readonly Vector2 NextPreviewPos = new Vector2(ContainerHalfWidth + 1.6f, 2.6f);

    // 궤적 점선
    public const int TrajectoryDots = 40;
    public const float TrajectoryDotSpacing = 0.06f; // 점 사이 시간 간격(초)
    public const float TrajectoryDotSize = 0.09f;
    public static readonly Color TrajectoryColor = new Color(1f, 1f, 1f, 0.9f);

    // 머지 반짝임
    public const float MergeFlashDuration = 0.18f;
    public const float MergeFlashScale = 1.6f;   // 조각 지름 대비 빛 크기
    public const float MergeFlashAlpha = 0.55f;  // 시작 밝기 (약하게)

    // 게임오버
    public const float LimitLineY = 2.6f;
    public const float OverLineGrace = 1f;   // 착지(첫 충돌) 후 판정 제외 시간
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
