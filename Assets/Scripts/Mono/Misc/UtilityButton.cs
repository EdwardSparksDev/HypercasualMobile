using UnityEngine;


public class UtilityButton : MonoBehaviour
{
    #region Methods
    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    #endregion
}
