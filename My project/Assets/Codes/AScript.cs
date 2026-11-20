using UnityEngine;

public class AScript : MonoBehaviour
{
    void Start()
    {
        Cofre cofre = new Cofre("Cofre nacional", 22134);
        Jogador player = new Jogador();

        cofre.MostrarStatus();

        cofre.Abrir(23412);

        cofre.MostrarStatus();

        cofre.Abrir(22134);

        cofre.MostrarStatus();

        cofre.Fechar();

        cofre.MostrarStatus();

        Debug.Log(player.Vida);
    }

    void Update()
    {
        
    }
}

public class Cofre
{
    public string nome;
    private int senha;
    public bool aberto;

    public Cofre(string nome, int senha)
    {
        this.nome = nome;
        this.senha = senha;
        aberto = false;
    }

    public void Abrir(int senhaDigitada)
    {
        if (senhaDigitada == senha)
        {
            Debug.Log("Cofre aberto!");
            aberto = true;
        }
        else
        {
            Debug.Log("Senha incorreta.");
        }
    }

    public void Fechar()
    {
        if (aberto)
        {
            Debug.Log("Cofre fechado.");
            aberto = false;
        }
        else
        {
            Debug.Log("O cofre já está fechado.");
        }
    }

    public void MostrarStatus()
    {
        Debug.Log($"Nome: {nome}");

        if (aberto)
        {
            Debug.Log("Aberto: Sim");
        }
        else
        {
            Debug.Log("Aberto: Não");
        }
    }
}

public class Jogador
{
    private int vida = 100;

    public int Vida
    {
        get
        {
            return vida;
        }

        set
        {
            if (vida >= 0)
            {
                vida = value;
            }
        }
    }

    public void ReceberDano(int dano)
    {
        vida -= dano;
    }
}