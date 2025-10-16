using System;
using System.Collections;
using UnityEngine;


public class GameManager : Singleton<GameManager>
{
    #region Data

    #region Local
    WaitForSeconds gameOverDelayWFS;

    static bool initialized;
    static bool highFPS;
    static int currentFPS;
    #endregion


    #region Serialized
    [Header("Settings")]
    [SerializeField] float gameOverReloadDelay;

    [Header("References")]
    [SerializeField] AudioClip ac_GameOver;
    #endregion


    #region Events
    public static Action changeFps;
    public static Action<int> fpsChanged;
    #endregion


    #region Properties
    public static int CurrentFPS => currentFPS;
    #endregion

    #endregion


    #region Mono
    protected override void Awake()
    {
        base.Awake();

        if (!initialized)
        {
            initialized = true;
            OnChangeFPS();
            gameOverDelayWFS = new WaitForSeconds(gameOverReloadDelay);
        }
    }


    private void OnEnable()
    {
        changeFps += OnChangeFPS;

        GameOverTrigger.gameOver += OnGameOver;
    }


    private void OnDisable()
    {
        changeFps -= OnChangeFPS;

        GameOverTrigger.gameOver -= OnGameOver;
    }
    #endregion


    #region Methods
    private void OnChangeFPS()
    {
        highFPS = !highFPS;

        if (highFPS)
            currentFPS = 60;
        else
            currentFPS = 30;

        Application.targetFrameRate = currentFPS;
        fpsChanged?.Invoke(currentFPS);
    }


    private void OnGameOver()
    {
        StartCoroutine(GameOverCR());
    }


    private IEnumerator GameOverCR()
    {
        SoundManager.Instance.PlaySound2D(E_MixerTypes.SFX, ac_GameOver, "GameOver");

        yield return gameOverDelayWFS;

        SceneLoader.loadScene?.Invoke("GameScene");
    }
    #endregion
}
