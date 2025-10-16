using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;


public class FruitsSpawner : MonoBehaviour
{
    #region Data

    #region Local
    Sprite[] spawnableFruitsSprites;
    E_FruitType[] spawnableFruitsTypes;

    GameObject currentFruit;
    E_FruitType nextFruitType;

    WaitForSeconds spawnDelayWFS;

    bool active = true;
    string fruitKey;
    #endregion


    #region Serialized
    [Header("Settings")]
    [SerializeField] float spawnDelay;
    [SerializeField] Fruit[] spawnableFruits;

    [Header("References")]
    [SerializeField] Transform fruitSpawn;
    [SerializeField] Transform fruitsContainer;
    [SerializeField] AudioClip ac_FruitsMerged;
    #endregion


    #region Events
    public static Action getNextFruit;
    public static Action<Fruit[]> upgradeFruits;
    #endregion

    #endregion


    #region Mono
    private void Awake()
    {
        spawnDelayWFS = new WaitForSeconds(spawnDelay);

        LoadSpawnableFruits();
        GetNextFruit(true);
    }


    private void OnEnable()
    {
        getNextFruit += OnGetNextFruit;
        upgradeFruits += OnUpgradeFruits;

        GameOverTrigger.gameOver += OnGameOver;
    }


    private void OnDisable()
    {
        getNextFruit -= OnGetNextFruit;
        upgradeFruits -= OnUpgradeFruits;

        GameOverTrigger.gameOver -= OnGameOver;
    }
    #endregion


    #region Methods
    private void OnGetNextFruit()
    {
        StartCoroutine(GetNextFruitCR());
    }


    private IEnumerator GetNextFruitCR()
    {
        yield return spawnDelayWFS;
        GetNextFruit();
    }


    private void OnUpgradeFruits(Fruit[] fruits)
    {
        if (!fruits[1].gameObject.activeSelf) return;

        fruits[1].gameObject.SetActive(false);
        fruits[0].gameObject.SetActive(false);

        SoundManager.Instance.PlaySound2D(E_MixerTypes.SFX, ac_FruitsMerged, fruits[1].name,
            new AudioSourceSettings() { pitch = fruits[1].PitchOnMerge });

        if ((int)fruits[0].FruitType == Enum.GetNames(typeof(E_FruitType)).Length - 1) return;

        E_FruitType upgradedType = (E_FruitType)((int)fruits[0].FruitType + 1);
        GameObject upgradedFruit = GameObjectPoolManager.Instance.GetGameObjectInstance(upgradedType.ToString());
        upgradedFruit.transform.parent = fruitsContainer;
        upgradedFruit.transform.position = (fruits[0].transform.position + fruits[1].transform.position) / 2;
        upgradedFruit.GetComponent<Fruit>().ToggleFruit(true);

        if (active)
            SessionData.updateScore?.Invoke(fruits[1].ScoreOnMerge);
    }


    private void OnGameOver()
    {
        active = false;
    }


    private void LoadSpawnableFruits()
    {
        spawnableFruitsSprites = new Sprite[spawnableFruits.Length];
        spawnableFruitsTypes = new E_FruitType[spawnableFruits.Length];

        for (int i = 0; i < spawnableFruits.Length; i++)
        {
            spawnableFruitsSprites[i] = spawnableFruits[i].GetComponent<SpriteRenderer>().sprite;
            spawnableFruitsTypes[i] = spawnableFruits[i].FruitType;
        }
    }


    private void GetNextFruit(bool firstRoll = false)
    {
        if (!active) return;

        if (firstRoll)
            fruitKey = spawnableFruitsTypes[Random.Range(0, spawnableFruitsTypes.Length)].ToString();
        else
            fruitKey = nextFruitType.ToString();

        PlayerController.equipNewFruit(GameObjectPoolManager.Instance.GetGameObjectInstance(fruitKey));

        nextFruitType = spawnableFruitsTypes[Random.Range(0, spawnableFruitsTypes.Length)];
        UIController.updateNextFruit?.Invoke(spawnableFruitsSprites[(int)nextFruitType]);
    }
    #endregion
}
