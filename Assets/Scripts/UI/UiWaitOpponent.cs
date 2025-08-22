using Photon.Pun;
using UnityEngine;
using UnityEngine.UI;

public class UiWaitOpponent : MonoBehaviour
{
    [SerializeField] private Button cancelButton;

    void Start()
    {
        cancelButton.onClick.AddListener(OnCancel);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void OnCancel()
    {
        PhotonNetwork.LeaveRoom();
        Hide();
    }
}