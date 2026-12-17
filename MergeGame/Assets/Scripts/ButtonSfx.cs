using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>메뉴 버튼 효과음 (#89): 마우스가 올라가면 hover, 누르면 click을 낸다. MenuUi가 버튼마다 붙인다.</summary>
[RequireComponent(typeof(Button))]
public class ButtonSfx : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    Button button;

    void Awake() => button = GetComponent<Button>();

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button.IsInteractable()) Sfx.Play(Sfx.Sound.Hover);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && button.IsInteractable()) Sfx.Play(Sfx.Sound.Click);
    }
}
