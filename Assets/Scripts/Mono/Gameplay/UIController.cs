using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UIController : MonoBehaviour
{
    #region Data

    #region Serialized
    [Header("References")]
    [SerializeField] TMP_Text txt_Score;
    [SerializeField] TMP_Text txt_BestScore;
    [SerializeField] Image img_NextFruit;
    #endregion


    #region Events
    public static Action<int> updateScore;
    public static Action<int> updateBestScore;
    public static Action<Sprite> updateNextFruit;
    #endregion

    #endregion


    #region Mono
    private void OnEnable()
    {
        updateScore += OnUpdateScore;
        updateBestScore += OnUpdateBestScore;
        updateNextFruit += OnUpdateNextFruit;
    }


    private void OnDisable()
    {
        updateScore -= OnUpdateScore;
        updateBestScore -= OnUpdateBestScore;
        updateNextFruit -= OnUpdateNextFruit;
    }
    #endregion


    #region Methods
    private void OnUpdateScore(int score)
    {
        txt_Score.text = score.ToString();
    }


    private void OnUpdateBestScore(int bestScore)
    {
        txt_BestScore.text = bestScore.ToString();
    }


    private void OnUpdateNextFruit(Sprite fruitSprite)
    {
        img_NextFruit.sprite = fruitSprite;
    }
    #endregion
}
