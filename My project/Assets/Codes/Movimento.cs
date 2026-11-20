using UnityEngine;

public class Movimento : MonoBehaviour
{
    public Vector3 movimentoChegado = new Vector3(-11.159f, 0.498f, -9.765f);
    public float velocidade = 10;

    void Start()
    {

    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, movimentoChegado, velocidade * Time.deltaTime);
    }
}
