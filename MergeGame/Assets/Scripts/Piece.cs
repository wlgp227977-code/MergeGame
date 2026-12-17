using UnityEngine;

/// <summary>건축자재 블록 하나(Piece 프리팹, 1m 정사각형). 머지 판정은 MergeResolver, 하중은 WeightSystem, 균열은 CrackSystem이 한다.</summary>
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class Piece : MonoBehaviour
{
    [Tooltip("균열 표시 (자식 오브젝트). 단계마다 crackStages의 스프라이트로 바꾼다.")]
    [SerializeField] SpriteRenderer crackOverlay;

    [Tooltip("균열 단계 1~3 스프라이트 (첫 균열, 확대, 심각)")]
    [SerializeField] Sprite[] crackStages;

    /// <summary>생성 순서대로 붙는 고유 ID. 머지 결과 위치의 3순위 기준.</summary>
    public int Id { get; private set; }
    public int Tier { get; private set; }
    public bool IsMerging { get; set; }
    public bool IsReleased { get; private set; }

    public Rigidbody2D Body { get; private set; }
    public BoxCollider2D Collider { get; private set; }

    /// <summary>위에서 받은 하중(자기 무게 제외). WeightSystem이 물리 단계마다 계산한다.</summary>
    public float Load { get; set; }

    /// <summary>받은 하중이 지지 한계를 넘었다. 균열(#17)이 이 상태를 본다.</summary>
    public bool IsOverloaded { get; set; }

    /// <summary>토대까지 블록으로 이어져 받쳐지고 있다(토대 위, 또는 받쳐진 블록 위). WeightSystem이 계산한다. 높이 기록(#19)은 받쳐진 블록만 센다.</summary>
    public bool IsSupported { get; set; }

    /// <summary>하중 초과가 이어진 시간. CrackSystem이 관리한다(초과가 풀리면 0).</summary>
    public float CrackTime { get; set; }

    /// <summary>하중이 한계 아래로 내려간 뒤 이어진 시간. CrackRecoveryDelay를 넘으면 균열이 회복된다.</summary>
    public float UnderLimitTime { get; set; }

    /// <summary>0 = 균열 없음, 1~3 = 균열 단계.</summary>
    public int CrackStage { get; private set; }

    public void Init(GameManager owner, int id, int tier, bool released)
    {
        Id = id;
        Tier = tier;

        var data = PieceTiers.Get(tier);
        transform.localScale = Vector3.one * PieceTiers.BlockSize;

        var sr = GetComponent<SpriteRenderer>();
        PieceTiers.ApplyLook(sr, tier);
        // 등급이 높을수록 위에 그리고, 균열은 블록 바로 위에 그린다.
        sr.sortingOrder = tier * 2;

        if (crackOverlay != null)
        {
            crackOverlay.sortingOrder = tier * 2 + 1;
            crackOverlay.gameObject.SetActive(false);
        }

        Body = GetComponent<Rigidbody2D>();
        Collider = GetComponent<BoxCollider2D>();
        Body.mass = data.weight;

        if (released)
        {
            Release();
            awaitingLanding = false; // 머지로 생긴 블록은 떨어진 게 아니므로 drop 소리를 내지 않는다
        }
        else Body.simulated = false;
    }

    /// <summary>Dropper가 놓아 준 뒤 아직 아무것에도 닿지 않았다. 처음 닿을 때 drop 효과음(#89)을 낸다.</summary>
    bool awaitingLanding;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!awaitingLanding) return;
        awaitingLanding = false;
        Sfx.Play(Sfx.Sound.Drop);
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
        awaitingLanding = true;
        Body.simulated = true;
        Body.bodyType = RigidbodyType2D.Dynamic;
    }
}
