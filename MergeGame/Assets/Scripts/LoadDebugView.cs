using UnityEngine;

/// <summary>
/// 디버그: F1로 켜고 끈다. 블록마다 "받은 하중 / 지지 한계"를 블록 위에 적고, 초과한 블록은 빨간 글씨로 보여 준다.
/// </summary>
public class LoadDebugView : MonoBehaviour
{
    PieceSpawner spawner;
    GameInput input;
    GameManager game;
    Camera cam;
    GUIStyle style;
    GUIStyle titleStyle;

    const float TitleMargin = 12f; // 화면 왼쪽·아래 가장자리와 제목 사이 (px)

    public bool Visible { get; set; }

    public void Init(PieceSpawner pieceSpawner, GameInput gameInput, GameManager gameManager)
    {
        spawner = pieceSpawner;
        input = gameInput;
        game = gameManager;
        cam = Camera.main;
    }

    void Update()
    {
        if (input != null && input.ToggleLoadDebug.WasPressedThisFrame()) Visible = !Visible;
    }

    void OnGUI()
    {
        // OnGUI는 모든 캔버스 위에 그려지므로 ESC 메뉴(#78)가 열려 있으면 그리지 않는다 (#123)
        if (!Visible || spawner == null || cam == null || (game != null && game.IsPaused)) return;
        style ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 14, fontStyle = FontStyle.Bold };
        titleStyle ??= new GUIStyle(style) { alignment = TextAnchor.LowerLeft, normal = { textColor = Color.black } };

        // 제목은 토대에서 떨어지게 화면 왼쪽 아래 구석에, 가장자리에서 조금 띄워 둔다 (#145)
        GUI.Label(new Rect(TitleMargin, Screen.height - TitleMargin - 24, 400, 24), "LOAD / SUPPORT LIMIT", titleStyle);
        foreach (var p in spawner.Pieces)
        {
            if (p == null || !p.IsReleased) continue;
            var data = PieceTiers.Get(p.Tier);
            Vector3 s = cam.WorldToScreenPoint(p.transform.position);
            string limit = data.isUnlimited ? "∞" : data.loadLimit.ToString("0.#");
            style.normal.textColor = p.IsOverloaded ? Color.red : Color.black;
            GUI.Label(new Rect(s.x - 50, Screen.height - s.y - 12, 100, 24), $"{p.Load:0.#}/{limit}", style);
        }
    }
}
