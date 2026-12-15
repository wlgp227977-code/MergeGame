using UnityEngine;

/// <summary>단계 데이터(크기·점수·외형)를 한곳에 모은 표. 인덱스 = 단계.</summary>
public static class PieceTiers
{
    /// <summary>조각 외형. Sprite가 null이면 프리팹의 기본 원 스프라이트를 쓰고 Color로 칠한다.</summary>
    public readonly struct Appearance
    {
        public readonly Color Color;
        public readonly Sprite Sprite;

        public Appearance(Color color, Sprite sprite = null)
        {
            Color = color;
            Sprite = sprite;
        }

        public static Appearance FromHex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color color);
            return new Appearance(color);
        }
    }

    public readonly struct Tier
    {
        public readonly float Radius;
        /// <summary>이 단계가 머지로 만들어질 때 얻는 점수.</summary>
        public readonly int Score;
        public readonly Appearance Look;

        public Color Color => Look.Color;

        public Tier(float radius, string hex, int score)
        {
            Radius = radius;
            Score = score;
            Look = Appearance.FromHex(hex);
        }
    }

    // [변형 자리] 자재 5등급(나무·돌·시멘트·철·특수 합금, docs/game-design.md 3장)의 무게·지지 한계·무제한 여부는 이 표에 더한다.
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

    public static Tier Get(int tier) => All[tier];

    /// <summary>외형을 SpriteRenderer에 입힌다. 스프라이트가 지정되지 않았으면 기존 스프라이트를 유지한다.</summary>
    public static void ApplyLook(SpriteRenderer sr, int tier)
    {
        var look = Get(tier).Look;
        if (look.Sprite != null) sr.sprite = look.Sprite;
        sr.color = look.Color;
    }
}
