using UnityEngine;

public class JumpScareSystem : MonoBehaviour
{
    public float tempo = 0f;
    public float velocidade = 20;

    private Vector3 destino = new Vector3(-0.04f, 0.875f, -2.303f);
    private bool jumpScare = false;

    void Start()
    {
        
    }

    void Update()
    {
        tempo += Time.deltaTime;

        if (tempo >= 5)
        {
            jumpScare = true;
        }

        if (jumpScare)
        {
            transform.position = Vector3.MoveTowards(transform.position, destino, velocidade * Time.deltaTime);
        }

        if (transform.position ==  destino)
        {
            Destroy(this);
        }
    }
}
