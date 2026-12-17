using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 대기 조각(마우스를 따라다니는 블록)을 HUD 위에 그린다 (#173).
/// HUD는 Screen Space - Overlay라 월드 스프라이트를 항상 덮으므로, 대기 중에는 조각의 SpriteRenderer를 끄고
/// 같은 모양의 UI 이미지를 HUD(정렬 0)·KEYS 버튼(5)보다 위, ESC 메뉴(10)·팝업(20)보다 아래 캔버스에 화면 위치로 그린다.
/// 놓거나 게임이 멈추면(게임 오버·메뉴) 원래 스프라이트로 되돌린다.
/// </summary>
[DefaultExecutionOrder(1000)] // 카메라 따라가기·조각 이동이 끝난 뒤 화면 위치를 맞춘다
public class HeldPieceView : MonoBehaviour
{
    const int SortingOrder = 6;

    GameManager game;
    Dropper dropper;
    Camera cam;
    Image image;
    SpriteRenderer hidden; // 지금 꺼 둔 대기 조각의 스프라이트
    float canvasRefPpu = 100f;

    public void Init(GameManager owner, Dropper pieceDropper)
    {
        game = owner;
        dropper = pieceDropper;
        cam = Camera.main;

        // 배율 없는 캔버스: 크기·위치를 화면 픽셀로 바로 쓴다
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SortingOrder;
        canvasRefPpu = canvas.referencePixelsPerUnit;

        var go = new GameObject("HeldPiece", typeof(RectTransform));
        go.transform.SetParent(transform, false);
        image = go.AddComponent<Image>();
        image.raycastTarget = false;
        image.rectTransform.anchorMin = image.rectTransform.anchorMax = Vector2.zero;
        go.SetActive(false);
    }

    void LateUpdate()
    {
        var piece = dropper != null && game != null && game.IsPlaying ? dropper.Current : null;
        var sr = piece != null && !piece.IsReleased ? piece.GetComponent<SpriteRenderer>() : null;

        if (sr != hidden)
        {
            if (hidden != null) hidden.enabled = true;
            hidden = sr;
        }

        if (sr == null || cam == null || sr.sprite == null)
        {
            if (sr != null) sr.enabled = true;
            hidden = null;
            image.gameObject.SetActive(false);
            return;
        }

        sr.enabled = false;
        image.gameObject.SetActive(true);
        image.sprite = sr.sprite;
        image.color = sr.color;
        image.type = sr.drawMode == SpriteDrawMode.Simple ? Image.Type.Simple : Image.Type.Sliced;

        // 월드 크기: Sliced/Tiled는 sr.size, Simple은 스프라이트 크기. 여기에 스케일을 곱한다.
        Vector2 local = sr.drawMode == SpriteDrawMode.Simple ? (Vector2)sr.sprite.bounds.size : sr.size;
        var t = sr.transform;
        Vector2 worldSize = Vector2.Scale(local, t.lossyScale);

        Vector3 center = cam.WorldToScreenPoint(t.position);
        Vector3 right = cam.WorldToScreenPoint(t.position + Vector3.right * worldSize.x);
        Vector3 up = cam.WorldToScreenPoint(t.position + Vector3.up * worldSize.y);

        var rt = image.rectTransform;
        rt.pivot = sr.sprite.pivot / sr.sprite.rect.size;
        rt.sizeDelta = new Vector2(Mathf.Abs(right.x - center.x), Mathf.Abs(up.y - center.y));
        rt.position = new Vector3(center.x, center.y, 0f);
        rt.rotation = Quaternion.Euler(0f, 0f, t.eulerAngles.z);
        // Sliced 테두리를 월드에서와 같은 화면 두께로: 테두리 화면 px = border × refPPU / (spritePPU × 배율)
        //   월드에서는 border / spritePPU × 스케일 × (월드 1단위당 화면 px) 이므로 배율 = refPPU / (스케일 × 단위당 px)
        float pxPerUnit = worldSize.x > 0f ? rt.sizeDelta.x / worldSize.x : 1f;
        float scale = Mathf.Max(0.0001f, Mathf.Abs(t.lossyScale.x) * pxPerUnit);
        image.pixelsPerUnitMultiplier = canvasRefPpu / scale;
    }

    void OnDisable()
    {
        if (hidden != null) hidden.enabled = true;
        hidden = null;
    }
}
