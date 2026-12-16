using UnityEngine;
using UnityEngine.AI;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class EnemyController : MonoBehaviour
{
    /*[SerializeField] EnemyData data;

    int maxHealth;
    int curHealth;*/

    [SerializeField] public GameObject target;
    [SerializeField] public GameObject player;
    [SerializeField] EnemyPoint[] destinations;

    private int Roll = 0;

    public enum estado
    {
        Wander,
        Chase
    }

    private estado estadoActual = estado.Wander;

    NavMeshAgent agent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        Roll = Random.Range(0, 2);
    }

    // Update is called once per frame
    void Update()
    {
        switch (estadoActual)
        {
            case estado.Wander:
                SetTarget(destinations[Roll]);
                SetSpeed();
                Move();
                break;
            case estado.Chase:
                if (target)
                {
                    SetTarget(player);
                    SetSpeed();
                    Move();
                }
                break;
        }
    }

    void Move()
    {
        agent.destination = target.transform.position;
    }

    public void SetTarget(EnemyPoint newTarget)
    {
        target = newTarget.gameObject;
    }

    public EnemyPoint ChooseRandomTarget()
    {
        var suma = 0f;
        foreach (EnemyPoint destination in destinations)
        {
            suma += destination.Weight;
        }
        var value = Random.Range(0, suma);
        suma = 0;
        foreach (EnemyPoint destination in destinations)
        {
            suma += destination.Weight;
            if (value <= suma)
            {
                return destination;
            }
        }
        return null;
    }

    void SetSpeed()
    {
        float distancia = Vector3.Distance(player.transform.position, transform.position);
        if(distancia > 5)
        {
            agent.speed = 2;
        }
        else
        {
            agent.speed = 1;
        }
        if(distancia < 5)
        {
            Debug.Log("Cambio a Chase");
            estadoActual = estado.Chase;
        }
        else
        {
            Roll = Random.Range(0, 2);
            estadoActual = estado.Wander;
        }
    }
}
