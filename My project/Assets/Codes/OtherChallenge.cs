using UnityEngine;

public class OtherChallenge : MonoBehaviour
{
    void Start()
    {
        Pacote pacote;

        pacote.Nome = "Caixa Misteriosa";
        pacote.Peso = 12.5;
        pacote.Status = StatusEntrega.EmTransporte;

        Debug.Log($"Nome: {pacote.Nome}.\n" +
            $"Peso: {pacote.Peso}.\n" +
            $"Status: {pacote.Status}.");

        try
        {
            int[] numeros = { 1, 2, 3 };

            int value = Random.Range(0, 10);

            Debug.Log(numeros[value]);
        }
        catch
        {
            Debug.Log("Entrega inválida!");
        }
    }

    void Update()
    {
        
    }
}

enum StatusEntrega
{
    Pendente,
    EmTransporte,
    Entregue,
    Cancelado
}

struct Pacote
{
    public string Nome;
    public double Peso;
    public StatusEntrega Status;
}