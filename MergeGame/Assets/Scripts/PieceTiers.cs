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
        new Tier(0.25f, "#E84A5F", 1),
        new Tier(0.33f, "#FF847C", 3),
        new Tier(0.42f, "#FECEA8", 6),
        new Tier(0.52f, "#F9D56E", 10),
        new Tier(0.62f, "#99B898", 15),
        new Tier(0.74f, "#3FB8AF", 21),
        new Tier(0.86f, "#5D9CEC", 28),
        new Tier(0.99f, "#7E57C2", 36),
        new Tier(1.13f, "#C06C84", 45),
        new Tier(1.28f, "#F67280", 55),
        new Tier(1.45f, "#FFFFFF", 66),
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

    public static Tier Get(int tier) => All[tier];
}
