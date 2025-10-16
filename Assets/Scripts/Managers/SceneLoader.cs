using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class SceneLoader : Singleton<SceneLoader>
{
    Image[] splitLoadingScreen;
    float[,] lerpMatrix;
    bool loading;

    [Header("Settings")]
    [SerializeField] float fadeOutTime;
    [SerializeField] float fadeInTime;
    [SerializeField] float loadingDelay;
    [SerializeField] AnimationCurve fadeOutAnim;
    [SerializeField] AnimationCurve fadeInAnim;

    // Events for scene loading callbacks
    public static Action<string> loadScene;
    public static Action beforeSceneLoad;
    public static Action afterSceneLoad;


    protected override void Awake()
    {
        base.Awake();

        GetComponents();
        CalculateLerpMatrix();
    }


    private void OnEnable()
    {
        loadScene += LoadScene;
    }


    private void OnDisable()
    {
        loadScene -= LoadScene;
    }


    // Load a scene with a loading screen
    public void LoadScene(string sceneName)
    {
        if (!loading)
            StartCoroutine(LoadSceneCoroutine(sceneName));
    }


    // Coroutine for loading a scene with fade-in and fade-out
    private IEnumerator LoadSceneCoroutine(string sceneName)
    {
        loading = true;
        beforeSceneLoad?.Invoke(); // Trigger event before loading the scene

        yield return StartCoroutine(FadeOut());
        yield return StartCoroutine(LoadSceneAsyncWithProgressBar(sceneName));
        yield return StartCoroutine(FadeIn());

        afterSceneLoad?.Invoke(); // Trigger event after loading the scene
        loading = false;
    }


    // Coroutine for loading a scene asynchronously with a progress bar
    private IEnumerator LoadSceneAsyncWithProgressBar(string sceneName)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        float startingTime = Time.time;

        yield return new WaitForSeconds(loadingDelay - (Time.time - startingTime));

        operation.allowSceneActivation = true;

        yield return new WaitUntil(() => operation.isDone);
    }


    // Coroutine for fading in
    private IEnumerator FadeIn()
    {
        splitLoadingScreen[0].transform.position = new Vector2(lerpMatrix[0, 1], splitLoadingScreen[0].transform.position.y);
        splitLoadingScreen[1].transform.position = new Vector2(lerpMatrix[1, 1], splitLoadingScreen[1].transform.position.y);
        float startingTime = Time.time;
        yield return null;

        float t = startingTime - Time.time;
        while (t < fadeInTime)
        {
            splitLoadingScreen[0].transform.position =
                new Vector2(Mathf.Lerp(lerpMatrix[0, 1], lerpMatrix[0, 0], t / fadeInTime),
                splitLoadingScreen[0].transform.position.y);
            splitLoadingScreen[1].transform.position =
                new Vector2(Mathf.Lerp(lerpMatrix[1, 1], lerpMatrix[1, 0], t / fadeInTime),
                splitLoadingScreen[1].transform.position.y);
            t += Time.deltaTime;
            yield return null;
        }

        splitLoadingScreen[0].gameObject.SetActive(false);
        splitLoadingScreen[1].gameObject.SetActive(false);
    }


    // Coroutine for fading out
    private IEnumerator FadeOut()
    {

        splitLoadingScreen[0].transform.position = new Vector2(lerpMatrix[0, 0], splitLoadingScreen[0].transform.position.y);
        splitLoadingScreen[1].transform.position = new Vector2(lerpMatrix[1, 0], splitLoadingScreen[1].transform.position.y);
        splitLoadingScreen[0].gameObject.SetActive(true);
        splitLoadingScreen[1].gameObject.SetActive(true);

        float t = 0;
        while (t < fadeOutTime)
        {
            splitLoadingScreen[0].transform.position =
                new Vector2(Mathf.Lerp(lerpMatrix[0, 0], lerpMatrix[0, 1], fadeOutAnim.Evaluate(t / fadeOutTime)),
                splitLoadingScreen[0].transform.position.y);
            splitLoadingScreen[1].transform.position =
                new Vector2(Mathf.Lerp(lerpMatrix[1, 0], lerpMatrix[1, 1], fadeOutAnim.Evaluate(t / fadeOutTime)),
                splitLoadingScreen[1].transform.position.y);
            t += Time.deltaTime;
            yield return null;
        }

        ResetLoadingScreenPosition();
    }


    private void GetComponents()
    {
        splitLoadingScreen = GetComponentsInChildren<Image>(true);
        for (int i = 0; i < splitLoadingScreen.Length; i++)
        {
            splitLoadingScreen[i].rectTransform.sizeDelta = new Vector2(Screen.width / 2, Screen.height);
            splitLoadingScreen[i].gameObject.SetActive(false);
        }

        ResetLoadingScreenPosition();
    }


    private void ResetLoadingScreenPosition()
    {
        splitLoadingScreen[0].transform.position = new Vector2(Screen.width / 4, Screen.height / 2);
        splitLoadingScreen[1].transform.position = new Vector2(Screen.width / 4 * 3, Screen.height / 2);
    }


    private void CalculateLerpMatrix()
    {
        lerpMatrix = new float[splitLoadingScreen.Length, 2];

        lerpMatrix[0, 0] = -splitLoadingScreen[0].rectTransform.rect.width / 2;
        lerpMatrix[1, 0] = splitLoadingScreen[1].rectTransform.rect.width / 2 + Screen.width;
        lerpMatrix[0, 1] = splitLoadingScreen[0].rectTransform.rect.width / 2;
        lerpMatrix[1, 1] = splitLoadingScreen[1].rectTransform.rect.width / 2 + Screen.width / 2;
    }
}

