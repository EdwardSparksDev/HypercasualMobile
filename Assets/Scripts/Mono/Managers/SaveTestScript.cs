using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SaveTestScript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI numberText;
    Button yourButton;
    Data myData;
    int i;
    string filePath = "RandomNumber";

    private void Awake()
    {
        yourButton = GetComponent<Button>();
        myData = new Data();
    }

    void Start()
    {
        SaveManager<SaveTestScript>.GetKeys();
        // Carica i dati solo se esistono
        myData = SaveManager<Data>.LoadData(filePath,false);
        if (myData != null)
        {
            i = myData.number;
        }
        else
        {
            myData=new Data();
            i = Random.Range(0, 100);
            myData.number = i;
        }
        Updatetext(i);
        if (yourButton != null)
            yourButton.onClick.AddListener(OnButtonClick);
        else
            Debug.LogError("Missing Button Reference.");
    }

    void OnButtonClick()
    {
        i = Random.Range(0, 100);
        myData.number = i;
        Updatetext(i);
        Debug.Log("Saving");
        SaveManager<Data>.SaveData(myData, filePath,false);
        //SaveManager<Data>.SaveData(myData, "randomNumber");
    }
    void Updatetext(int value)
    {
        numberText.text = value.ToString();
    } 
}

[System.Serializable]
public class Data
{
    public int number;
}
