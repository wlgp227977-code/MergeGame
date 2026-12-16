using UnityEngine;

/// <summary>건축자재 한 등급의 데이터 (docs/game-design.md 3장, 9장 데이터 관리).</summary>
[CreateAssetMenu(menuName = "MergeGame/Material Data", fileName = "Material")]
public class MaterialData : ScriptableObject
{
    [Tooltip("자재 이름 (나무, 돌, ...)")]
    public string materialName;

    [Tooltip("등급 (1부터)")]
    public int grade = 1;

    [Tooltip("무게. Rigidbody2D 질량으로도 쓴다.")]
    public float weight = 1f;

    [Tooltip("하중 지지 한계. isUnlimited가 켜져 있으면 무시한다.")]
    public float loadLimit = 10f;

    [Tooltip("하중 지지 한계 없음 (특수 합금). 일반 숫자 비교와 구분하기 위한 값.")]
    public bool isUnlimited;

    [Tooltip("같은 자재 2개가 머지되면 만들어지는 자재. 비어 있으면 최종 등급(머지 안 됨).")]
    public MaterialData mergeResult;

    [Header("외형")]
    [Tooltip("자재 색. 스프라이트가 없을 때 블록 색이고, 파괴될 때 파편 색으로도 쓴다.")]
    public Color color = Color.white;

    [Tooltip("블록 이미지. 1m × 1m로 늘려 원래 색 그대로 그린다. 비어 있으면 프리팹의 기본 블록 스프라이트를 자재 색으로 칠한다.")]
    public Sprite sprite;

    [Tooltip("이 자재 전용 프리팹. 비어 있으면 공용 블록 프리팹을 쓴다.")]
    public Piece prefab;

    public bool IsFinal => mergeResult == null;
}
