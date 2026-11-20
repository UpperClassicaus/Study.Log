using UnityEngine;
using UnityEngine.AI;

public class TEnemyAI : MonoBehaviour
{
    [ReadOnly] private bool emMovimento = false;

    [SerializeField] private float velocidade = 7.5f;
    [SerializeField] private float distanciaParada = 1.5f;

    public Transform player;

    private NavMeshAgent agente;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();

        agente.speed = velocidade;
        agente.stoppingDistance = distanciaParada;

        Perseguir();
    }

    void Update()
    {
        if (emMovimento)
        {
            agente.SetDestination(player.position);
        }
    }

    public void Perseguir()
    {
        emMovimento = true;
    }

    public void Parar()
    {
        emMovimento = false;

        agente.isStopped = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.None;
        rb.isKinematic = false;
        rb.useGravity = true;

        Destroy(agente);
    }
}
