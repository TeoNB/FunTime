using UnityEngine;

public class EnemyPoint : MonoBehaviour
{
    [SerializeField] private float baseWeight = 1;
    private float AddedWeight {get; set;}
    private Transform location { get { return transform; } }
    public float Weight { get { return baseWeight + AddedWeight; } }
    private float DecreaseSpeed;
    void Start()
    {
        AddedWeight = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (AddedWeight > 0)
        {
            AddedWeight -= DecreaseSpeed * Time.deltaTime;
        } else
        {
            AddedWeight = 0;
        }
        
    }

    public void playerPass()
    {
        AddedWeight += Weight / 10;
    }
}
