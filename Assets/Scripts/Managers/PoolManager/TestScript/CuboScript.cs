using System.Collections;
using UnityEngine;

public class CuboScript : PoolObject
{
    IEnumerator Corout()
    {
        yield return new WaitForSeconds(Random.Range(1, 5));
        gameObject.SetActive(false);
    }
}
