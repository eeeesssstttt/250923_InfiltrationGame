using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] GameObject guard;
    public enum GameState
    {
        playing,
        win,
        loss
    }

    private GameState gameState;

    private void ChangeState(GameState newGameState)
    {

    }

    public void PlayerHasLost()
    {
        gameState = GameState.loss;
    }

    public void PlayerHasWon()
    {
        gameState = GameState.win;
    }

    private void Start()
    {
        gameState = GameState.playing;
    }

    private void Update()
    {
        Debug.Log(gameState);
    }
}
