using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UiRoomPanel : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Text roomText;
    public string RoomName => roomText.text;

    private Color defaultColor;
    private Color selectedtColor = Color.blue;

    void Awake()
    {
        defaultColor = roomText.color;
    }

    void Start()
    {
        GameEvents.OnRoomPanelClick += OnRoomPanelClick;
    }

    void OnDestroy()
    {
        GameEvents.OnRoomPanelClick -= OnRoomPanelClick;
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        GameEvents.InvokeOnRoomPanelClick(this);
    }

    public void Show()
    {
        roomText.color = defaultColor;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void SetRoomText(string text)
    {
        roomText.text = text;
    }

    private void OnRoomPanelClick(UiRoomPanel roomPanel)
    {
        roomText.color = roomPanel == this ? selectedtColor : defaultColor;
    }
}