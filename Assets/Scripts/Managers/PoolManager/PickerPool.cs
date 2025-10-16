using UnityEngine;

public class PickerPool : MonoBehaviour
{
    #region DATA


    [SerializeField] string tagCubo;
    [SerializeField] string tagSfera;


    #endregion



    #region MONOBEHAVIOUR

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
            SpawnSmth(tagCubo);
        if (Input.GetMouseButtonDown(1))
            SpawnSmth(tagCubo);
    }

    private void SpawnSmth(string tag)
    {
        GameObject gameObject = GameObjectPoolManager.Instance.GetGameObjectInstance(tag);
    }
    #endregion



    #region METHODS

    #endregion
}
