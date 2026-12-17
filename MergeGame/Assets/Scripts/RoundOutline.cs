using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 끊기지 않는 글자 외곽선 (#163).
/// 기본 Outline은 대각선 4방향으로만 복사해 그려서, 두꺼울수록 가로·세로 획 옆이 비어 끊겨 보인다.
/// 원 둘레 여러 방향으로 복사해 그려 외곽선을 고르게 잇는다.
/// Outline을 상속하므로 GetComponent&lt;Outline&gt;()로 색 바꾸기·끄기가 그대로 된다.
/// 반지름은 effectDistance의 x 크기를 쓴다.
/// </summary>
public class RoundOutline : Outline
{
    const int Directions = 16;

    readonly List<UIVertex> verts = new List<UIVertex>();

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive()) return;

        verts.Clear();
        vh.GetUIVertexStream(verts);
        int original = verts.Count;
        int needed = original * (Directions + 1);
        if (verts.Capacity < needed) verts.Capacity = needed;

        float radius = Mathf.Abs(effectDistance.x);
        int start = 0;
        for (int i = 0; i < Directions; i++)
        {
            float a = i * Mathf.PI * 2f / Directions;
            int end = verts.Count;
            // 원본 글자 정점(start..start+original)을 복사해 밀어 둔다. 복사본이 앞쪽, 원본이 맨 뒤에 남아 위에 그려진다.
            ApplyShadowZeroAlloc(verts, effectColor, start, start + original, Mathf.Cos(a) * radius, Mathf.Sin(a) * radius);
            start = end;
        }

        vh.Clear();
        vh.AddUIVertexTriangleStream(verts);
    }
}
