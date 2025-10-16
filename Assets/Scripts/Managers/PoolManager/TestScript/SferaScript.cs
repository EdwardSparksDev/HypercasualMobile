using System.Collections;
using UnityEngine;

public class SferaScript : PoolObject
{
    public string TagForPool { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

    protected override void OnEnable()
    {
        base.OnEnable();
        StartCoroutine(Corout());
    }

    IEnumerator Corout()
    {
        yield return new WaitForSeconds(Random.Range(1, 3));
        gameObject.SetActive(false);
    }

    public void EnabledObj()
    {
        throw new System.NotImplementedException();
    }

    public void DisabledObj()
    {
        throw new System.NotImplementedException();
    }
}
