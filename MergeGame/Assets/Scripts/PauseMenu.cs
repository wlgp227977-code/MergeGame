using UnityEngine;

/// <summary>
/// ESC 메뉴 (#78): 게임 화면 위에 반투명 덮개와 RESUME / OPTIONS / EXIT 버튼을 띄운다.
/// 여닫기와 일시정지는 GameManager가 맡고, 이 클래스는 화면만 만든다.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    static readonly Color DimColor = new Color(0.05f, 0.08f, 0.18f, 0.6f);

    // HUD(기본 0)보다 위에 그린다
    const int SortingOrder = 10;

    GameObject root;

    public bool IsOpen => root.activeSelf;

    public void Init(UnityEngine.Events.UnityAction onResume)
    {
        MenuUi.EnsureEventSystem();
        MenuUi.AddCanvas(gameObject, SortingOrder);

        root = new GameObject("Panel", typeof(RectTransform));
        root.transform.SetParent(transform, false);
        var rt = (RectTransform)root.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        // 덮개가 클릭을 받아 뒤의 게임으로 넘어가지 않게 한다
        MenuUi.CreateFullScreenImage(root.transform, "Dim", DimColor);
        MenuUi.CreateText(root.transform, "Title", "PAUSED", 72, MenuUi.TextColor, new Vector2(0f, 170f), new Vector2(800f, 100f));

        const float step = MenuUi.ButtonHeight + MenuUi.ButtonGap;
        MenuUi.CreateButton(root.transform, "ResumeButton", "RESUME", MenuUi.StartColor, 40f, onResume);
        MenuUi.CreateButton(root.transform, "OptionsButton", "OPTIONS", MenuUi.OptionsColor, 40f - step, null);
        MenuUi.CreateButton(root.transform, "ExitButton", "EXIT", MenuUi.ExitColor, 40f - step * 2f, MenuUi.QuitGame);

        root.SetActive(false);
    }

    public void Show(bool show) => root.SetActive(show);
}
