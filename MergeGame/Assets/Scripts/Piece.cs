using UnityEngine;

/// <summary>원형 조각 하나(Piece 프리팹). 같은 단계와 닿으면 머지를 요청하고, 경계선을 넘으면 붉은 빛으로 경고한다.</summary>
[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(SpriteRenderer))]
public class Piece : MonoBehaviour
{
    [Tooltip("경계선 경고용 붉은 빛 (자식 오브젝트)")]
    [SerializeField] SpriteRenderer warningGlow;

    public int Tier { get; private set; }
    public bool IsMerging { get; set; }
    public bool IsReleased { get; private set; }

    /// <summary>드롭(또는 생성) 후 경과 시간.</summary>
    public float AliveTime { get; private set; }

    /// <summary>윗면이 경계선 위에 머문 연속 시간. 게임오버 판정은 GameOverWatcher가 한다.</summary>
    public float OverLineTime { get; private set; }

    public Rigidbody2D Body { get; private set; }

    GameManager game;

    public void Init(GameManager owner, int tier, bool released)
    {
        game = owner;
        Tier = tier;

        var data = PieceTiers.Get(tier);
        transform.localScale = Vector3.one * (data.Radius * 2f);

        var sr = GetComponent<SpriteRenderer>();
        PieceTiers.ApplyLook(sr, tier);
        // 단계가 높을수록 위에 그리고, 경고 빛은 자기 조각 바로 아래에 그린다.
        sr.sortingOrder = tier * 2 + 1;

        if (warningGlow != null)
        {
            warningGlow.sortingOrder = tier * 2;
            warningGlow.transform.localScale = Vector3.one * GameConfig.WarningGlowScale;
            warningGlow.gameObject.SetActive(false);
        }

        Body = GetComponent<Rigidbody2D>();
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

        // 게임오버 후에는 경고 빛을 켠 채로 깜빡임만 멈춘다.
        if (game != null && !game.IsPlaying)
        {
            if (warningGlow != null && warningGlow.gameObject.activeSelf) warningGlow.color = GameConfig.WarningColor;
            return;
        }

        AliveTime += Time.deltaTime;

        float top = transform.position.y + PieceTiers.Get(Tier).Radius;
        if (AliveTime > GameConfig.OverLineGrace && top > GameConfig.LimitLineY)
            OverLineTime += Time.deltaTime;
        else
            OverLineTime = 0f;

        UpdateWarningGlow();
    }

    // [변형 자리] 블록 무게·지지 한계와 균열 단계 연출(docs/game-design.md 5·6장)은 조각 상태로 여기에 붙인다.
    void UpdateWarningGlow()
    {
        if (warningGlow == null) return;

        bool warn = OverLineTime > 0f;
        if (warningGlow.gameObject.activeSelf != warn) warningGlow.gameObject.SetActive(warn);
        if (!warn) return;

        // 닿은 순간 가장 밝게 시작해 WarningBlinkPeriod마다 한 번씩 깜빡인다.
        float phase = OverLineTime / GameConfig.WarningBlinkPeriod * Mathf.PI * 2f;
        float pulse = 0.5f + 0.5f * Mathf.Cos(phase);
        var c = GameConfig.WarningColor;
        c.a *= pulse;
        warningGlow.color = c;
    }

    void OnCollisionEnter2D(Collision2D c) => TryMerge(c);
    void OnCollisionStay2D(Collision2D c) => TryMerge(c);

    void TryMerge(Collision2D c)
    {
        if (game == null) return;
        if (!c.collider.TryGetComponent(out Piece other)) return;
        if (!MergeRules.CanMerge(this, other)) return;
        // 두 조각 모두 콜백을 받으므로 한쪽만 처리
        if (GetInstanceID() > other.GetInstanceID()) return;

        game.Merger.TryMerge(this, other);
    }
}
