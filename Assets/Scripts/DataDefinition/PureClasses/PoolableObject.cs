using UnityEngine;

[System.Serializable]
public class PoolableObject
{
	public string key;
	public GameObject pooledObject;
	public int quantity;
	public bool canGrow;

	public PoolableObject(string key, GameObject pooledObject, int quantity = 1, bool canGrow = true)
	{
		this.key = key;
		this.pooledObject = pooledObject;
		this.quantity = quantity;
		this.canGrow = canGrow;
	}
}
