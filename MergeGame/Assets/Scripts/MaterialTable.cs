using UnityEngine;

/// <summary>자재 등급 표. 인덱스 0 = 1등급. 게임은 이 에셋 하나로 모든 자재 데이터를 읽는다.</summary>
[CreateAssetMenu(menuName = "MergeGame/Material Table", fileName = "MaterialTable")]
public class MaterialTable : ScriptableObject
{
    [Tooltip("낮은 등급부터 순서대로")]
    public MaterialData[] materials;

    [Tooltip("투하 후보: 1등급부터 이 개수만큼 (#14에서 분포 결정)")]
    public int droppableCount = 2;

    public int IndexOf(MaterialData data) => System.Array.IndexOf(materials, data);
}
