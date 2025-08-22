using UnityEngine;

public class PlayerState : MonoBehaviour
{
    private int id;
    private int playerTurnId;
    private GamePhase currentPhase;

    public int Id => id;
    public static PlayerState instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        
        DontDestroyOnLoad(gameObject);
    }

    public void SetId(int id)
    {
        this.id = id;
    }

    public void SetPlayerTurnId(int id)
    {
        playerTurnId = id;
    }

    public void SetCurrentPhase(GamePhase gamePhase)
    {
        currentPhase = gamePhase;
    }
    
    public bool IsMyTurn() => id == playerTurnId;
}

public enum GamePhase
{
    MainMenu,
    Play,
}