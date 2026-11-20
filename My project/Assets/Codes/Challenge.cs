using UnityEngine;

public class Challenge : MonoBehaviour
{
    void Start()
    {
        SmartDoor smartDoor = new SmartDoor("Porta da sala do The Butcher", "74539");

        smartDoor.Interagir();

        smartDoor.Abrir("43218");

        smartDoor.MostrarStatus();

        smartDoor.Abrir("14326");

        smartDoor.MostrarStatus();

        smartDoor.Abrir("74539");

        smartDoor.MostrarStatus();

        smartDoor.Fechar();

        smartDoor.MostrarStatus();
    }

    void Update()
    {
        
    }
}

public interface IInteragivel
{
    public void Interagir();
}

public class SmartDoor : IInteragivel
{
    // Atributos:
    private string nome;
    private bool aberta;
    private string senha;

    // Construtor:
    public SmartDoor(string nomeDaPorta, string senhaDaPorta)
    {
        nome = nomeDaPorta;
        aberta = false;
        senha = senhaDaPorta;
    }

    // Métodos:
    public void Abrir(string senhaDigitada)
    {
        if (senhaDigitada == senha)
        {
            Debug.Log("Porta aberta.");
            aberta = true;
        }
        else
        {
            Debug.Log("Senha incorreta.");
        }
    }

    public void Fechar()
    {
        Debug.Log("Porta fechada.");
        aberta = false;
    }

    public void MostrarStatus()
    {
        if (!aberta)
        {
            Debug.Log($"Porta: {nome}.\n" +
            $"Status: Fechada.");
        }
        else
        {
            Debug.Log($"Porta: {nome}.\n" +
            $"Status: Aberta.");
        }
    }

    public void Interagir()
    {
        Debug.Log("Digite a senha para abrir a porta.");
    }

    // Propriedade:
    public string Nome
    {
        get
        {
            return nome;
        }

        set
        {
            if (string.IsNullOrEmpty( value ))
            {
                Debug.Log("Por favor, digite um nome.");
            }
            else
            {
                nome = value;
            }
        }
    }
}