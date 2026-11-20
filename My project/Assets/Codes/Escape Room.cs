using UnityEngine;
using System;
using UnityEngine.Pool;

public class EscapeRoom : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}

public class Player
{
    // Atributos:
    public bool temChave = false;
    public bool temPedra = false;
    public bool pertoDaMesa = false;
    public bool pertoDaPorta = false;
}

public class Stalker
{
    // Atributos:
    public bool foraDaCasa = true;
    public bool naFrenteDaPorta = true;
}

public class Porta
{
    // Atributos:
    public bool aberta = false;
    public bool trancada = true;
}

public class Mesa
{
    // Atributos:
    public Planta plantaEmCima = new Planta();
    public Chave chaveEmCima = new Chave();
}

public class Janela
{
    // Atributos:
    public bool quebrada = false;
}

public class Planta
{
    // Atributos:
    public bool comPedras = true;
}

public class Chave
{
    // Atributos:
    public bool comJogador = false;
    public bool naMesa = true;
}
