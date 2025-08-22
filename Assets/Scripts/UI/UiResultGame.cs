using System;
using UnityEngine;
using UnityEngine.UI;

public class UiResultGame : MonoBehaviour
{
    [SerializeField] private Transform resultWindow;
    [SerializeField] private Text textResult;
    [SerializeField] private Button okButton;

    void Start()
    {
        GameEvents.OnGameOver += OnGameOver;
        resultWindow.gameObject.SetActive(false);
        okButton.onClick.AddListener(OnOkButtonClicked);
    }

    private void OnGameOver(int winner)
    {
        if (winner == PlayerState.instance.Id)
        {
            textResult.text = "You win!";
        }
        else if (winner == -1)
        {
            textResult.text = "Draw!";
        }
        else
        {
            textResult.text = "You lose";
        }
        
        resultWindow.gameObject.SetActive(true);
    }

    private void OnOkButtonClicked()
    {
        GameEvents.InvokeOnReturnToLobby();
    }

    private void OnDestroy()
    {
        GameEvents.OnGameOver -= OnGameOver;
    }
}