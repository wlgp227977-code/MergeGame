using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// ESC 메뉴 (#78): 게임 화면 위에 반투명 덮개와 RESUME / RECORDS / OPTIONS / MAIN MENU / EXIT 버튼을 띄운다.
/// RECORDS는 기록 팝업(#97), OPTIONS는 Options 팝업(#95)을 열고, MAIN MENU는 시작화면으로 돌아간다(#105).
/// 나무 버튼 그림이 있으면 같은 그림을 늘린 나무 판 위에 시작화면과 같은 나무 버튼을 놓고, 없으면 예전 색 버튼으로 그린다.
/// 여닫기와 일시정지는 GameManager가 맡고, 이 클래스는 화면만 만든다.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    static readonly Color DimColor = new Color(0.05f, 0.08f, 0.18f, 0.6f);
    static readonly Color TitleColor = new Color32(0xFF, 0xC9, 0x3C, 0xFF); // UI 강조

    // HUD(기본 0)보다 위에 그린다
    const int SortingOrder = 10;

    // 나무 버튼을 쓸 때의 배치 (캔버스 기준 1280x720). 버튼 크기는 시작화면과 같다.
    static readonly Vector2 ArtButtonSize = new Vector2(300f, 60f);
    const float ArtButtonGap = 14f;
    const float ArtButtonTopY = 110f;
    const int ArtButtonFontSize = 28;
    const float ArtTitleY = 200f;
    static readonly Vector2 BoardPos = new Vector2(0f, -5f);
    static readonly Vector2 BoardSize = new Vector2(420f, 510f);
    const float BoardBorderRefHeight = 80f; // 판 나무 틀이 버튼보다 조금 굵게 보이게 (버튼은 60)
    // 그림이 없을 때의 배치
    const float PlainTitleY = 260f;
    const float PlainButtonTopY = 140f;

    GameObject root;
    OptionsMenu options;
    RecordsMenu records;

    public bool IsOpen => root.activeSelf;

    public void Init(UnityEngine.Events.UnityAction onResume, Sprite buttonSprite = null)
    {
        // OPTIONS·RECORDS 버튼이 띄우는 팝업 (#95, #105). 따로 된 캔버스로 이 메뉴 위에 그린다.
        options = new GameObject("OptionsMenu").AddComponent<OptionsMenu>();
        options.Init(buttonSprite);
        records = new GameObject("RecordsMenu").AddComponent<RecordsMenu>();
        records.Init(buttonSprite, () => root.SetActive(true));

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

        if (buttonSprite != null)
        {
            // 판도 버튼과 같은 나무 판자 그림을 늘려 쓴다. 안쪽 나무결은 빼고 단색으로 (#137)
            MenuUi.CreatePlainBoard(root.transform, "Board", buttonSprite, BoardPos, BoardSize, BoardBorderRefHeight);

            var title = MenuUi.CreateText(root.transform, "Title", "PAUSED", 60, TitleColor, new Vector2(0f, ArtTitleY), new Vector2(800f, 90f));
            title.GetComponent<Outline>().effectColor = MenuUi.WoodTextColor;

            float step = ArtButtonSize.y + ArtButtonGap;
            CreateArtButton("ResumeButton", "RESUME", buttonSprite, ArtButtonTopY, onResume);
            CreateArtButton("RecordsButton", "RECORDS", buttonSprite, ArtButtonTopY - step, OpenRecords);
            CreateArtButton("OptionsButton", "OPTIONS", buttonSprite, ArtButtonTopY - step * 2f, OpenOptions);
            CreateArtButton("MainMenuButton", "MAIN MENU", buttonSprite, ArtButtonTopY - step * 3f, GoToTitle);
            CreateArtButton("ExitButton", "EXIT", buttonSprite, ArtButtonTopY - step * 4f, MenuUi.QuitGame);
        }
        else
        {
            MenuUi.CreateText(root.transform, "Title", "PAUSED", 72, MenuUi.TextColor, new Vector2(0f, PlainTitleY), new Vector2(800f, 100f));

            const float step = MenuUi.ButtonHeight + MenuUi.ButtonGap;
            MenuUi.CreateButton(root.transform, "ResumeButton", "RESUME", MenuUi.StartColor, PlainButtonTopY, onResume);
            MenuUi.CreateButton(root.transform, "RecordsButton", "RECORDS", MenuUi.RecordsColor, PlainButtonTopY - step, OpenRecords);
            MenuUi.CreateButton(root.transform, "OptionsButton", "OPTIONS", MenuUi.OptionsColor, PlainButtonTopY - step * 2f, OpenOptions);
            MenuUi.CreateButton(root.transform, "MainMenuButton", "MAIN MENU", MenuUi.OptionsColor, PlainButtonTopY - step * 3f, GoToTitle);
            MenuUi.CreateButton(root.transform, "ExitButton", "EXIT", MenuUi.ExitColor, PlainButtonTopY - step * 4f, MenuUi.QuitGame);
        }

        root.SetActive(false);
    }

    void CreateArtButton(string name, string label, Sprite sprite, float y, UnityEngine.Events.UnityAction onClick)
    {
        MenuUi.CreateSpriteButton(root.transform, name, label, sprite, ArtButtonSize, ArtButtonFontSize, y, onClick);
    }

    public void Show(bool show)
    {
        if (!show)
        {
            options.Cancel(); // 메뉴째 닫히면 저장하지 않은 Options 변경은 버린다
            if (records.IsOpen) records.Close();
        }
        root.SetActive(show);
    }

    /// <summary>
    /// Options·RECORDS 팝업이 떠 있으면 닫고(Options는 취소) true. ESC가 ESC 메뉴보다 먼저 이것을 닫게 한다.
    /// </summary>
    public bool ClosePopup()
    {
        if (options.IsOpen)
        {
            options.Cancel();
            return true;
        }
        if (records.IsOpen)
        {
            records.Close();
            return true;
        }
        return false;
    }

    void OpenRecords()
    {
        // 팝업이 떠 있는 동안 ESC 메뉴 판은 숨기고, 닫히면 다시 보인다
        root.SetActive(false);
        records.Open();
    }

    void GoToTitle()
    {
        // 지금까지의 최고 높이 기록을 저장하고 시작화면으로 (멈춘 시간은 GameManager.OnDestroy가 되돌린다)
        PlayerPrefs.Save();
        SceneManager.LoadScene(TitleScreen.TitleSceneName);
    }

    void OpenOptions()
    {
        // 팝업이 떠 있는 동안 ESC 메뉴 판은 숨기고, 닫히면 다시 보인다
        root.SetActive(false);
        options.Open(() => root.SetActive(true));
    }
}
