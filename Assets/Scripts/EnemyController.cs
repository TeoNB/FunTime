using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    /*[SerializeField] EnemyData data;

    int maxHealth;
    int curHealth;*/

    [SerializeField] public GameObject target;

    NavMeshAgent agent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /*maxHealth = data.GetMaxHealth();
        curHealth = maxHealth;*/

        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if (target)
        {
            Move();
        }
    }

    void Move()
    {
        agent.destination = target.transform.position;
    }

    public void SetTarget(GameObject newTarget)
    {
        target = newTarget;
    }

    /*public void GetDamage(int amount)
    {
		Debug.Log("OUCH!!");

		curHealth -= amount;
        if (curHealth < 0)
        {
            Destroy(this.gameObject);
        }
    }*/
}
