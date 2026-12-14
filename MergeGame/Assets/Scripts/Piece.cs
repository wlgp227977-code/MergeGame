using UnityEngine;

/// <summary>원형 조각 하나. 같은 단계와 닿으면 GameManager에 머지를 요청한다.</summary>
[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(SpriteRenderer))]
public class Piece : MonoBehaviour
{
    public int Tier { get; private set; }
    public bool IsMerging { get; set; }
    public bool IsReleased { get; private set; }

    /// <summary>드롭(또는 생성) 후 경과 시간.</summary>
    public float AliveTime { get; private set; }

    /// <summary>윗면이 경계선 위에 머문 연속 시간.</summary>
    public float OverLineTime { get; private set; }

    public Rigidbody2D Body { get; private set; }

    GameManager game;

    public void Init(GameManager owner, int tier, Sprite sprite, PhysicsMaterial2D material, bool released)
    {
        game = owner;
        Tier = tier;

        var data = PieceTiers.Get(tier);
        transform.localScale = Vector3.one * (data.Radius * 2f);

        var sr = GetComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = data.Color;
        sr.sortingOrder = tier;

        var col = GetComponent<CircleCollider2D>();
        col.radius = 0.5f; // 스프라이트 지름 1유닛 기준, 스케일로 크기 결정
        col.sharedMaterial = material;

        Body = GetComponent<Rigidbody2D>();
        Body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        Body.interpolation = RigidbodyInterpolation2D.Interpolate;
        Body.mass = data.Radius * data.Radius;

        if (released) Release();
        else Body.simulated = false;
    }

    /// <summary>대기 상태에서 물리 시뮬레이션으로 놓아 준다.</summary>
    public void Release()
    {
        IsReleased = true;
        AliveTime = 0f;
        Body.simulated = true;
        Body.bodyType = RigidbodyType2D.Dynamic;
    }

    void Update()
    {
        if (!IsReleased) return;
        AliveTime += Time.deltaTime;

        float top = transform.position.y + PieceTiers.Get(Tier).Radius;
        if (AliveTime > PieceTiers.OverLineGrace && top > PieceTiers.LimitLineY)
            OverLineTime += Time.deltaTime;
        else
            OverLineTime = 0f;
    }

    void OnCollisionEnter2D(Collision2D c) => TryMerge(c);
    void OnCollisionStay2D(Collision2D c) => TryMerge(c);

    void TryMerge(Collision2D c)
    {
        if (IsMerging || game == null) return;
        if (!c.collider.TryGetComponent(out Piece other)) return;
        if (other.IsMerging || other.Tier != Tier || Tier >= PieceTiers.MaxTier) return;
        // 두 조각 모두 콜백을 받으므로 한쪽만 처리
        if (GetInstanceID() > other.GetInstanceID()) return;

        game.Merge(this, other);
    }
}
