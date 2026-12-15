using UnityEngine;

/// <summary>건축자재 블록 하나(Piece 프리팹, 1m 정사각형). 머지 판정은 MergeResolver가 한다. 경계선을 넘으면 붉은 빛으로 경고한다.</summary>
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class Piece : MonoBehaviour
{
    [Tooltip("경계선 경고용 붉은 빛 (자식 오브젝트)")]
    [SerializeField] SpriteRenderer warningGlow;

    [Tooltip("균열 표시 (자식 오브젝트). 단계마다 crackStages의 스프라이트로 바꾼다.")]
    [SerializeField] SpriteRenderer crackOverlay;

    [Tooltip("균열 단계 1~3 스프라이트 (첫 균열, 확대, 심각)")]
    [SerializeField] Sprite[] crackStages;

    /// <summary>생성 순서대로 붙는 고유 ID. 머지 결과 위치의 3순위 기준.</summary>
    public int Id { get; private set; }
    public int Tier { get; private set; }
    public bool IsMerging { get; set; }
    public bool IsReleased { get; private set; }

    /// <summary>드롭(또는 생성) 후 경과 시간.</summary>
    public float AliveTime { get; private set; }

    /// <summary>윗면이 경계선 위에 머문 연속 시간. 게임오버 판정은 GameOverWatcher가 한다.</summary>
    public float OverLineTime { get; private set; }

    public Rigidbody2D Body { get; private set; }
    public BoxCollider2D Collider { get; private set; }

    /// <summary>위에서 받은 하중(자기 무게 제외). WeightSystem이 물리 단계마다 계산한다.</summary>
    public float Load { get; set; }

    /// <summary>받은 하중이 지지 한계를 넘었다. 균열(#17)이 이 상태를 본다.</summary>
    public bool IsOverloaded { get; set; }

    /// <summary>아래에서 받쳐지고 있다(토대나 다른 블록 위). WeightSystem이 계산한다. 높이 기록(#19)은 받쳐진 블록만 센다.</summary>
    public bool IsSupported { get; set; }

    /// <summary>하중 초과가 이어진 시간. CrackSystem이 관리한다(초과가 풀리면 0).</summary>
    public float CrackTime { get; set; }

    /// <summary>하중이 한계 아래로 내려간 뒤 이어진 시간. CrackRecoveryDelay를 넘으면 균열이 회복된다.</summary>
    public float UnderLimitTime { get; set; }

    /// <summary>0 = 균열 없음, 1~3 = 균열 단계.</summary>
    public int CrackStage { get; private set; }

    GameManager game;

    public void Init(GameManager owner, int id, int tier, bool released)
    {
        game = owner;
        Id = id;
        Tier = tier;

        var data = PieceTiers.Get(tier);
        transform.localScale = Vector3.one * PieceTiers.BlockSize;

        var sr = GetComponent<SpriteRenderer>();
        PieceTiers.ApplyLook(sr, tier);
        // 등급이 높을수록 위에 그린다. 경고 빛은 블록 바로 아래, 균열은 블록 바로 위.
        sr.sortingOrder = tier * 3 + 1;

        if (crackOverlay != null)
        {
            crackOverlay.sortingOrder = tier * 3 + 2;
            crackOverlay.gameObject.SetActive(false);
        }

        if (warningGlow != null)
        {
            warningGlow.sortingOrder = tier * 3;
            warningGlow.transform.localScale = Vector3.one * GameConfig.WarningGlowScale;
            warningGlow.gameObject.SetActive(false);
        }

        Body = GetComponent<Rigidbody2D>();
        Collider = GetComponent<BoxCollider2D>();
        Body.mass = data.weight;

        if (released) Release();
        else Body.simulated = false;
    }

    /// <summary>균열 단계를 바꾸고 표시를 갱신한다 (docs/game-design.md 6장: 단계마다 외형 변경).</summary>
    public void SetCrackStage(int stage)
    {
        if (stage == CrackStage) return;
        CrackStage = stage;
        if (crackOverlay == null) return;

        bool show = stage > 0 && crackStages != null && stage <= crackStages.Length;
        crackOverlay.gameObject.SetActive(show);
        if (show) crackOverlay.sprite = crackStages[stage - 1];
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

        float top = transform.position.y + PieceTiers.HalfSize;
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
}
