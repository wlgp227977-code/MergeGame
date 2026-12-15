using UnityEngine;

/// <summary>단계별 크기·색·점수와 게임 상수를 한곳에 모아 둔 설정.</summary>
public static class PieceTiers
{
    public struct Tier
    {
        public readonly float Radius;
        public readonly Color Color;
        public readonly int Score;

        public Tier(float radius, string hex, int score)
        {
            Radius = radius;
            ColorUtility.TryParseHtmlString(hex, out Color);
            Score = score;
        }
    }

    // 인덱스 = 단계. Score는 이 단계가 머지로 만들어질 때 얻는 점수.
    public static readonly Tier[] All =
    {
        // 연두 계열을 뺀 파스텔 톤. 인접 단계끼리 색상이 겹치지 않게 배치.
        new Tier(0.25f, "#FFB3C1", 1),   // 핑크
        new Tier(0.33f, "#AEE2FF", 3),   // 하늘
        new Tier(0.42f, "#FFF1A8", 6),   // 크림 옐로
        new Tier(0.52f, "#CDB4FF", 10),  // 라벤더
        new Tier(0.62f, "#FFCBA4", 15),  // 피치
        new Tier(0.74f, "#A0E7E5", 21),  // 민트 블루
        new Tier(0.86f, "#FFAAA5", 28),  // 코랄
        new Tier(0.99f, "#BDE0FE", 36),  // 베이비 블루
        new Tier(1.13f, "#E0BBE4", 45),  // 라일락
        new Tier(1.28f, "#FDDCB5", 55),  // 살구
        new Tier(1.45f, "#FFFFFF", 66),  // 최종
    };

    public static int MaxTier => All.Length - 1;

    /// <summary>드롭 후보: 0 ~ DroppableCount-1 단계 중 무작위.</summary>
    public const int DroppableCount = 5;

    // 컨테이너
    public const float ContainerHalfWidth = 3f;
    public const float FloorY = -4.5f;
    public const float WallTopY = 3.2f;
    public const float WallThickness = 0.3f;

    // 드롭·게임오버
    public const float DropY = 3.9f;
    public const float LimitLineY = 2.6f;
    public const float DropCooldown = 0.5f;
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

    public static Tier Get(int tier) => All[tier];
}
