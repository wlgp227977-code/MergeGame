using UnityEngine;

/// <summary>블록이 부서질 때의 파편 효과. 작은 조각들이 튀어 나가 떨어지며 사라진다(충돌 없음, 연출만).</summary>
public class Debris : MonoBehaviour
{
    Transform[] parts;
    Vector2[] velocities;
    float[] spins;
    SpriteRenderer[] renderers;
    Color baseColor;
    float age;

    public static void Burst(Vector2 position, float rotation, Color color, Sprite sprite)
    {
        var go = new GameObject("Debris");
        go.AddComponent<Debris>().Build(position, rotation, color, sprite);
    }

    void Build(Vector2 position, float rotation, Color color, Sprite sprite)
    {
        int n = GameConfig.DebrisCount;
        parts = new Transform[n];
        velocities = new Vector2[n];
        spins = new float[n];
        renderers = new SpriteRenderer[n];
        baseColor = color;

        var rot = Quaternion.Euler(0f, 0f, rotation);
        for (int i = 0; i < n; i++)
        {
            var part = new GameObject("Part");
            part.transform.SetParent(transform, false);
            // 블록 안 3×3 격자 근처에서 시작해 바깥으로 튄다.
            Vector2 offset = new Vector2((i % 3 - 1) * 0.3f, (i / 3 % 3 - 1) * 0.3f) + Random.insideUnitCircle * 0.05f;
            part.transform.position = position + (Vector2)(rot * offset);
            part.transform.rotation = Quaternion.Euler(0f, 0f, rotation + Random.Range(-30f, 30f));
            part.transform.localScale = Vector3.one * Random.Range(0.18f, 0.3f);

            var sr = part.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = 80;

            parts[i] = part.transform;
            renderers[i] = sr;
            Vector2 dir = offset.sqrMagnitude > 0.001f ? offset.normalized : Random.insideUnitCircle.normalized;
            velocities[i] = (Vector2)(rot * dir) * Random.Range(1.5f, GameConfig.DebrisSpeed) + Vector2.up * 1.5f;
            spins[i] = Random.Range(-360f, 360f);
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;
        age += dt;
        float t = age / GameConfig.DebrisLifetime;
        if (t >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        var c = baseColor;
        c.a = 1f - t;
        for (int i = 0; i < parts.Length; i++)
        {
            velocities[i] += Physics2D.gravity * dt;
            parts[i].position += (Vector3)(velocities[i] * dt);
            parts[i].Rotate(0f, 0f, spins[i] * dt);
            renderers[i].color = c;
        }
    }
}
