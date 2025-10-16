using UnityEngine;

public class PoolObject : MonoBehaviour
{
    [SerializeField] protected string keyForPool;
    protected virtual void OnEnable()
    {
        GameObjectPoolManager.ObjectEnabled?.Invoke(keyForPool, gameObject);
    }
    protected virtual void OnDisable()
    {
        GameObjectPoolManager.ObjectDisable?.Invoke(keyForPool, gameObject);
    }

    public void SetKey(in string key)
    {
        keyForPool = key;
    }
}