using System;
using System.Collections.Generic;
using UnityEngine;

public class GameObjectPoolManager : Singleton<GameObjectPoolManager>
{
    [SerializeField] private List<PoolableObject> poolableObjects;
    [SerializeField] private bool automatedStartOfPool;
    private Dictionary<string, LinkedList<GameObject>> pools = new Dictionary<string, LinkedList<GameObject>>();

    public static Action<string, GameObject> ObjectEnabled;
    public static Action<string, GameObject> ObjectDisable;

    protected override void Awake()
    {
        base.Awake();
        if (automatedStartOfPool)
            AutomatedInitPools();
    }
    protected virtual void OnEnable()
    {
        ObjectDisable += OnObjectDisable;
        ObjectEnabled += OnObjectEnabled;
    }

    protected virtual void OnDisable()
    {
        ObjectDisable -= OnObjectDisable;
        ObjectEnabled -= OnObjectEnabled;
    }

    private void AutomatedInitPools()
    {
        foreach (PoolableObject element in poolableObjects)
            pools.Add(element.key.ToUpper(), PopulatePool(element));
    }
    public void InitNewPool(PoolableObject poolableObjectRequested)
    {
        if (!poolableObjects.Contains(poolableObjectRequested))
        {
            poolableObjects.Add(poolableObjectRequested);
            pools.Add(poolableObjectRequested.key.ToUpper(), PopulatePool(poolableObjectRequested));
        }
        else
            Debug.LogWarning("The item requested has already a pool!");
    }

    private LinkedList<GameObject> PopulatePool(PoolableObject item)
    {
        LinkedList<GameObject> pool = new LinkedList<GameObject>();
        for (int i = 0; i < item.quantity; i++)
        {
            GameObject go = Instantiate(item.pooledObject, transform);
            go.name = go.name + "_" + i;
            go.SetActive(false);
            pool.AddLast(go);
        }
        return pool;
    }
    private void OnObjectEnabled(string key, GameObject go)
    {
        key = key.ToUpper();
        if (!go.activeInHierarchy)
        {
            go.SetActive(true);
            pools[key].Remove(go);
            pools[key].AddLast(go);
        }
    }
    public GameObject GetGameObjectInstance(string key)
    {
        key = key.ToUpper();
        if (pools.ContainsKey(key))
        {
            if (!pools[key.ToUpper()].Last.Value.activeInHierarchy)
                return GiveInstance(key);
            else
                return ExpandPool(key);
        }
        else
        {
            PoolableObject item = GetItemFromListPoolablePrefabs(key.ToUpper());
            if (item != null)
            {
                pools.Add(key, PopulatePool(item));
                return GiveInstance(key);
            }
            Debug.LogWarning($"An item with the given key doesn't exist -> {key}");
            return default;
        }
    }

    private GameObject ExpandPool(string key)
    {
        key = key.ToUpper();
        PoolableObject item = GetItemFromListPoolablePrefabs(key);
        if (item.canGrow && item != null)
        {
            pools[key].AddLast(Instantiate(item.pooledObject, transform));
            return GiveInstance(key);
        }
        Debug.LogWarning("Pool can't be enlarged");
        return null;
    }


    private PoolableObject GetItemFromListPoolablePrefabs(string key)
    {
        key = key.ToUpper();
        foreach (var item in poolableObjects)
        {
            if (key == item.key)
                return item;
        }
        return null;
    }

    private GameObject GiveInstance(string key)
    {
        key = key.ToUpper();
        GameObject obj = pools[key].Last.Value;
        pools[key].RemoveLast();
        obj.SetActive(true);
        pools[key].AddFirst(obj);
        return obj;
    }

    public void ClearAllNullObjects()
    {
        pools.Clear();
    }

    public List<string> GetListOfTags()
    {
        List<string> tags = new List<string>();
        foreach (var pool in pools)
            tags.Add(pool.Key);
        return tags;
    }

    public void DisableAllPools()
    {
        foreach (KeyValuePair<string, LinkedList<GameObject>> element in pools)
        {
            foreach (GameObject go in element.Value)
                go.SetActive(false);
        }
    }
    private void OnObjectDisable(string key, GameObject obj)
    {
        key = key.ToUpper();
        if (pools.ContainsKey(key))
        {
            if (pools[key].Remove(obj))
                pools[key].AddLast(obj);
        }
        else
        {
            PoolableObject newPoolableObject = new PoolableObject(key, obj);
            InitNewPool(newPoolableObject);
            Debug.LogWarning($"The {obj} item pool has been created since it didn't exist.\nIt has canGrow set to TRUE by default.");
        }
    }

    public void RemovePool(string key)
    {
        key = key.ToUpper();
        if (pools.ContainsKey(key))
        {
            pools.Remove(key);
            Debug.Log($"{key} pool has been successfully removed!");
        }
        else
            Debug.LogWarning($"{key} pool has been deleted!");
    }
}
