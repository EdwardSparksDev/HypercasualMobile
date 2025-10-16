using System;
using System.Collections;
using UnityEngine;


public class GameOverTrigger : MonoBehaviour
{
    #region Data

    #region Local
    Coroutine gameOverTimerCR;

    int triggerCounter;
    float timer;
    #endregion


    #region Serialized
    [Header("Settings")]
    [SerializeField] float gameOverTimer;
    #endregion


    #region Events
    public static Action gameOver;
    #endregion

    #endregion


    #region Mono
    private void OnTriggerEnter2D(Collider2D collision)
    {
        triggerCounter++;

        if (triggerCounter == 1)
        {
            if (gameOverTimerCR != null)
                StopCoroutine(gameOverTimerCR);
            gameOverTimerCR = StartCoroutine(GameOverTimerCR());
        }
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        triggerCounter--;

        if (triggerCounter == 0)
        {
            if (gameOverTimerCR != null)
                StopCoroutine(gameOverTimerCR);
            timer = 0f;
        }
    }
    #endregion


    #region Methods
    private IEnumerator GameOverTimerCR()
    {
        while (triggerCounter > 0 && timer < gameOverTimer)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        if (timer >= gameOverTimer)
            gameOver?.Invoke();
    }
    #endregion
}
