using System;
using UnityEngine;

public class GameLogicController : MonoBehaviour
{
    private bool IsPaused;
    private int gameScore;

    public Action OnGameOverWin;

    public Action<int> OnScoreChanged;

    private void Start()
    {
        gameScore = 0;
        AddGameScore(gameScore);
    }


    public bool IsGamePaused()
    {
        return IsPaused;
    }

    public void GamePause(bool isPaused)
    {
        IsPaused = isPaused;
        Time.timeScale = isPaused ? 0 : 1;
    }

    public void AddGameScore(int score)
    {
        gameScore += score;
        OnScoreChanged?.Invoke(gameScore);
    }

    public void ResetScore()
    {
        gameScore = 0;
        OnScoreChanged?.Invoke(gameScore);
    }

}
