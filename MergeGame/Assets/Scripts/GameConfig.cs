using UnityEngine;

/// <summary>단계와 무관한 게임 상수: 토대 크기, 머지·하중·균열 판정, 투하, 게임 오버, 카메라·화면 색.</summary>
public static class GameConfig
{
    // 토대 (docs/game-design.md 1장: 넓은 건축 토대, 벽 없음)
    public const float FoundationHalfWidth = 3f;   // 토대 폭 6m = 블록 6개
    public const float FoundationTopY = -4.5f;     // 블록이 놓이는 토대 윗면
    public const float FoundationThickness = 0.5f;
    public const float PlatformSurface = 0.17f;     // 토대 이미지에서 윗면(블록이 놓이는 선)의 위치: 잘라 낸 영역(알파 200 이상) 위에서부터 높이 비율. 풀 깔개 윗면 (잎은 그 위로 자람, #66)
    public const float OutOfBoundsY = -7f;         // 토대 밖으로 떨어진 블록을 지우는 높이 (화면 아래)
    public const float FoundationCenterX = 0f;      // 머지 결과 위치 2순위 거리 기준

    // 머지 (docs/game-design.md 4장)
    public const float MergeTouchGap = 0.08f;       // 두 블록 사이 거리가 이 이하이면 맞닿음으로 보고 머지 (면·모서리 모두, #40)
    public const float MergeTieEpsilon = 0.05f;     // 결과 위치 비교에서 같은 높이·거리로 보는 오차

    // 하중 (docs/game-design.md 5장)
    public const float SupportContactDepth = 0.25f; // 접촉점이 블록 중심보다 이만큼 아래여야 지지로 본다 (옆면 접촉 제외)
    public const float LoadEpsilon = 0.001f;        // 지지 한계와 같은 하중은 초과가 아니다

    // 옆 블록에 붙이기 (#36, #38): 새로 놓인 블록을 같은 층의 가장 가까운 블록 옆으로 미끄러뜨려 맞닿게
    public const float CenterPullSpeed = 5f;          // 미끄러지는 속도 (m/s). 토대 끝에서 끝(5 m)까지 1초, 보통 0.5초 안 → 다음 블록이 떨어지기 전에 합쳐짐
    public const float CenterPullTouchGap = 0.02f;    // 옆 블록과 이 거리 안이면 맞닿은 것으로 보고 멈춤 (머지 틈 0.08 m보다 작게)
    public const float CenterPullStopDistance = 0.01f;  // 갈 거리가 이보다 짧으면 멈추고 자리 잡음
    public const float CenterPullEdgeMargin = 0.15f;    // 위층 블록이 받침 블록 가장자리에서 걸쳐 나갈 수 있는 한계 = 반폭 - 이 값 (0.35 m)
    public const float CenterPullRestSpeed = 0.05f;      // 가로 속도가 이보다 작아야 자리 잡은 것으로 봄
    public const float CenterPullMaxAngle = 3f;         // 이보다 기울어진 블록(모서리로 기댐)은 끌지 않음
    public const float CenterPullMaxSpinSpeed = 20f;    // 이보다 빠르게 도는(흔들리는) 블록은 끌지 않음 (도/초)
    public const float CenterPullMaxSupportSpeed = 0.1f; // 받침 블록이 이보다 빠르게 옆으로 움직이면 위층 블록은 기다림
    public const float CenterPullProbe = 0.03f;       // 한 단계에 갈 거리보다 이만큼 더 앞까지 옆 블록을 살핀다
    public const float CenterPullMaxFallSpeed = 0.5f; // 위아래로 이보다 빠르면(떨어지는·튕기는 중) 움직이지 않음
    public const float CenterPullRowTolerance = 0.05f; // 받침 줄: 블록 바로 아래 줄로 보는 높이 오차 (#58: 미세한 높이 차로 받침에서 빠지지 않게)
    public const float CenterPullRowJoinGap = 0.1f;    // 받침 줄: 아래 줄 블록 사이 틈이 이 이하면 이어진 바닥으로 봄
    public const float CenterPullSettleDrop = 0.1f;    // 자리 잡은 블록이 그때 높이에서 이만큼 넘게 벗어나면 떨어진 것으로 보고 자리 잡음을 푼다 (#81, #84: 착지 충격의 튕김으로는 풀지 않음)
    public const float CenterPullRejoinGap = 0.05f;    // 혼자 자리 잡은 블록과 자리 잡은 이웃 사이 틈이 이보다 크면 다시 미끄러져 붙는다 (#83, 머지 틈 0.08 m보다 작게)
    public const float CenterPullRejoinTimeout = 2f;   // 머지로 빈자리가 생겨 다시 붙는 블록(#175): 이 시간 안에 못 붙으면 평소대로 그 자리에 자리 잡는다

    // 높이
    public const float HeightFallSpeed = 1f;        // 아래로 이보다 빠르게 움직이는 블록은 높이에서 뺀다 (무너지는 중, #30)

    // 점수 (#165, docs/game-design.md 8장 '점수')
    public const int MergeScoreBase = 10;         // 머지 점수 = 이 값 × 2^(만들어진 단계, 0부터). 단계가 하나 오를 때마다 두 배
    public const float HeightScoreStep = 5f;      // 이번 판 최고 높이가 이 간격(m)을 처음 넘을 때마다 보너스
    public const int HeightScorePerStep = 100;    // k번째 구간 보너스 = 이 값 × k (5m 100, 10m 200, ...)
    public const float ScorePopupRise = 1.2f;     // +점수 글자가 떠오르는 거리 (m)
    public const float ScorePopupLifetime = 0.9f; // +점수 글자가 사라지기까지 시간 (초)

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

    // 게임 오버: 토대 아래로 떨어진 블록 무게 합이 이 값 이상이면 끝 (docs/game-design.md 2장)
    public const float FallenWeightLimit = 30f;

    // 카메라 (#32): 탑 꼭대기가 화면 세로 중앙에 오도록 따라간다
    public const float CameraFollowTime = 0.3f;    // 따라가는 부드러움 (SmoothDamp 시간)
    public const float CameraFreeMoveSpeed = 8f;   // 방향키로 움직이는 속도 (m/s, #67)
    public const float CameraEdgeZone = 0.05f;     // 마우스를 대면 카메라가 움직이는 화면 위/아래 가장자리 (화면 높이 비율, #131)

    // 최고 높이 표시선 (#32)
    // 토대(반폭 3m)보다 넓되 NEXT 미리보기 블록 왼쪽 끝 앞에서 끝난다 (좌우 대칭이라 왼쪽도 같은 길이)
    public const float BestLineNextGap = 0.2f;
    public static readonly float BestLineHalfWidth = NextPreviewPos.x - PieceTiers.HalfSize - BestLineNextGap; // 3.9
    public const float BestLineDash = 0.3f;
    public const float BestLineGap = 0.2f;
    public const float BestLineThickness = 0.06f;
    public static readonly Color BestLineColor = new Color(1f, 1f, 1f, 0.85f); // 하늘색·남색 모두에서 보이는 흰색

    // 하늘 배경 (#32, #34): 토대 높이 연두 → SkySkyHeight(m)에서 하늘색 → SkyNavyHeight(m)에서 남색, 그 위는 남색
    public const float SkySkyHeight = 10f;
    public const float SkyNavyHeight = 30f;
    public static readonly Color SkyGroundColor = new Color32(0xC8, 0xF0, 0x8F, 0xFF); // 연두 (처음 배경색)
    public static readonly Color SkyBottomColor = new Color32(0x8E, 0xD3, 0xF5, 0xFF); // 하늘색
    public static readonly Color SkyTopColor = new Color32(0x16, 0x21, 0x46, 0xFF);    // 남색 (카메라 배경색)

    // 화면 색 (에디터 셋업에서 토대에 적용)
    public static readonly Color FoundationColor = new Color32(0x8A, 0x7F, 0x74, 0xFF); // 콘크리트 토대
}
