using UnityEngine;


public class Fruit : PoolObject
{
    #region Data

    #region Local
    Rigidbody2D rb;
    CircleCollider2D col;

    bool merging;
    #endregion


    #region Serialized
    [Header("Settings")]
    [SerializeField] E_FruitType fruitType;
    [SerializeField] int scoreOnMerge;
    [SerializeField] float pitchOnMerge;
    #endregion


    #region Properties
    public E_FruitType FruitType => fruitType;
    public int ScoreOnMerge => scoreOnMerge;
    public float PitchOnMerge => pitchOnMerge;
    #endregion

    #endregion


    #region Mono
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CircleCollider2D>();

        if (keyForPool == null)
            SetKey(fruitType.ToString());
    }


    protected override void OnEnable()
    {
        base.OnEnable();

        ToggleFruit(false);
        merging = false;
    }


    protected override void OnDisable()
    {
        base.OnDisable();

        ToggleFruit(false);
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if ((collision.gameObject.layer != gameObject.layer) || merging) return;
        if (collision.gameObject.GetComponent<Fruit>().FruitType != fruitType) return;
        merging = true;

        Fruit collisionFruit = collision.gameObject.GetComponent<Fruit>();
        FruitsSpawner.upgradeFruits?.Invoke(new Fruit[] { this, collisionFruit });
    }
    #endregion


    #region Methods
    public void ToggleFruit(bool enable)
    {
        rb.isKinematic = !enable;
        col.enabled = enable;

        transform.rotation = Quaternion.identity;
    }
    #endregion
}
