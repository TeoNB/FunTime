using UnityEngine;
using UnityEngine.AI;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class EnemyController : MonoBehaviour
{
    // Estados de la IA
    public enum estado
    {
        Wander,
        Chase,
        Idle,
        Inspect // Modo respiracion solo
    }

    // Modos del monstruo
    public enum modos
    {
        Normal,
        Respiracion,
        Alyx
    }

    // Referencias
    [SerializeField] public GameObject target;
    [SerializeField] public GameObject player;
    private Player playerScript;
    [SerializeField] EnemyPoint[] destinations;

    // Comportamiento
    [SerializeField] private float nearThreshold = 5f; // Rango de vision máximo durante los demás estados
    [SerializeField] private float visionRange = 8f; // Rango máximo de visión durante persecuciones
    [SerializeField] private float hiddenTime = 0f; // Tiempo que lleva el monstruo sin ver al jugador
    [SerializeField] private float chillThreshold = 6f; // Cantidad de tiempo que tiene que pasar el monstruo sin ver al jugador para cambiar de estado

    // Funcionalidad interna
    private estado estadoActual = estado.Wander;
    private modos modoActual = modos.Normal;
    private float distanceToPlayer { get { return DistanceToPlayer(); } }
    private bool hasArrived { get { return agent.remainingDistance <= 0; } }

    NavMeshAgent agent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        playerScript = player.GetComponent<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        StateUpdate(); //Cambio de estado
        StateBehavior(); //Comportamiento del estado
    }

    void Move()
    {
        agent.destination = target.transform.position;
    }

    public void SetTarget(EnemyPoint newTarget)
    {
        target = newTarget.gameObject;
    }

    public void SetTarget(GameObject newTarget)
    {
        target = newTarget;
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
            if (value >= suma)
            {
                return destination;
            }
        }
        return destinations[0];
    }

    void SetSpeed()
    {
        if(distanceToPlayer > nearThreshold)
        {
            agent.speed = 2;
        }
        else
        {
            agent.speed = 1;
        }
    }

    void StateChange(estado newState)
    {
        if (newState != estadoActual)
        {
            estadoActual = newState;
        }
        
    }

    void StateUpdate() {
        // Cambios desde cualquier estado
        if (DistanceToPlayer() < nearThreshold)
        {
            switch(modoActual)
            {
                case modos.Normal:
                    StateChange(estado.Chase);
                    break;
                case modos.Respiracion:
                    if (playerScript.isMoving)
                    {
                        StateChange(estado.Chase);
                    } else
                    {
                        StateChange(estado.Inspect);
                    }
                    break;
            }
            
        }

        // Cambios de estado específicos
        switch (estadoActual)
        {
            case estado.Wander:
                // Wander -> Idle
                if (hasArrived)
                {
                    StateChange(estado.Idle);
                }
                break;
            case estado.Chase:
                // Chase -> Wander
                if (Vector3.Distance(player.transform.position, transform.position) > nearThreshold)
                {
                    RaycastHit hit;
                    Physics.Raycast(transform.position, player.transform.position - transform.position, out hit);
                    if (hit.collider.gameObject != player)
                    {
                        hiddenTime += Time.deltaTime;
                        if (hiddenTime > chillThreshold)
                        {
                            StateChange(estado.Wander);
                        }
                    } else
                    {
                        hiddenTime -= Time.deltaTime;
                        hiddenTime = Mathf.Clamp(hiddenTime, 0, Mathf.Infinity);
                    }
                }
                break;
            case estado.Inspect:
                break;
            case estado.Idle:
                break;
        }
    }

    void StateBehavior()
    {
        switch (estadoActual)
        {
            case estado.Wander:
                SetTarget(ChooseRandomTarget());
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
            case estado.Idle:
                break;
            case estado.Inspecting:
                break;
        }
    }

    float DistanceToPlayer()
    {
        return (player.transform.position - transform.position).magnitude;
    }
}
