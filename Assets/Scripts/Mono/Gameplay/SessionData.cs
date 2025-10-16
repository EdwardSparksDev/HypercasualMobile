using System;
using UnityEngine;


public class SessionData : MonoBehaviour
{
    #region Data
    const string saveDataSlot = "Default";

    int score = 0;
    int bestScore;


    public static Action<int> updateScore;
    #endregion


    #region Mono
    private void Awake()
    {
        bestScore = SaveManager<int>.LoadData(saveDataSlot, false);

        UIController.updateScore?.Invoke(score);
        UIController.updateBestScore?.Invoke(bestScore);
    }


    private void OnEnable()
    {
        updateScore += OnUpdateScore;

        GameOverTrigger.gameOver += OnGameOver;
    }


    private void OnDisable()
    {
        updateScore -= OnUpdateScore;

        GameOverTrigger.gameOver -= OnGameOver;
    }
    #endregion


    #region Methods
    private void OnUpdateScore(int earnedScore)
    {
        score += earnedScore;
        UIController.updateScore?.Invoke(score);
    }


    private void OnGameOver()
    {
        if (score > bestScore)
            SaveManager<int>.SaveData(score, saveDataSlot, false);
    }
    #endregion
}
