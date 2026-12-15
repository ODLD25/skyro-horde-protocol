using System;
using Gameplay;
using UnityEngine;

public class RunState : MonoBehaviour
{
    public GameState gameState;
    public Action<GameState> stateChanged;

    public static RunState instance;

    void Awake()
    {
        gameState = GameState.Run;
    
        instance = this;
    }

    public void ChangeGameState(GameState newGameState)
    {
        gameState = newGameState;
        stateChanged?.Invoke(newGameState);
    }

    public bool Submit(ICommand command)
    {
        switch (command)
        {
            case MoveCommand moveCommand:
                if (gameState != GameState.Paused)
                {
                    moveCommand.Run();
                    return true;
                }
            break;

            case FireCommand fireCommand:
                if (gameState != GameState.Paused)
                {
                    fireCommand.Run();
                    return true;
                }
            break;
            
            case PauseCommand pauseCommand:
                if (gameState != GameState.GameOver)
                {
                    pauseCommand.Run();
                    return true;
                }
            break;
            
            case RetryCommand retryCommand:
                if (gameState == GameState.GameOver)
                {
                    retryCommand.Run();
                    return true;
                }
            break;
            case RotateCommand rotateCommand:
                if (gameState != GameState.Paused)
                {
                    rotateCommand.Run();
                    return true;
                }
            break;
        }

        return false;
    }
}

public enum GameState
{
    Run,
    Paused,
    GameOver
}