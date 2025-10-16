using TMPro;
using UnityEngine;


public class AppVersionDisplay : MonoBehaviour
{
    #region Mono
    private void Awake()
    {
        GetComponent<TMP_Text>().text = "v" + Application.version;
    }
    #endregion
}
