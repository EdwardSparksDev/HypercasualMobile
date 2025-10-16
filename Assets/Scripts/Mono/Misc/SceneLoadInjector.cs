using UnityEngine;


public class SceneLoadInjector : MonoBehaviour
{
    #region Data
    bool active = true;
    #endregion


    #region Mono
    private void OnEnable()
    {
        GameOverTrigger.gameOver += OnGameOver;
    }


    private void OnDisable()
    {
        GameOverTrigger.gameOver -= OnGameOver;
    }
    #endregion


    #region Methods
    private void OnGameOver()
    {
        active = false;
    }


    public void LoadScene(string sceneName)
    {
        if (active)
            SceneLoader.loadScene?.Invoke(sceneName);
    }
    #endregion
}
