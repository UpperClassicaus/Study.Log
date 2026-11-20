using UnityEngine;
using System.Collections.Generic;

public class Code : MonoBehaviour
{
    void Start()
    {
        Fantasma fantasma = new Fantasma("Fantasma", 130);
        Zumbi zumbi = new Zumbi("Zumbi", 95);
        TheButcher theButcher = new TheButcher("TheButcher", 175);

        List<Inimigo> inimigos = new();
        inimigos.Add(fantasma);
        inimigos.Add(zumbi);
        inimigos.Add(theButcher);

        foreach (Inimigo inimigo in  inimigos)
        {
            inimigo.MostrarStatus();
            inimigo.Atacar();
        }
    }

    void Update()
    {
        
    }
}

public class Inimigo
{
    public string Name;
    public int Life;

    public Inimigo(string name, int life)
    {
        Name = name;
        Life = life;
    }

    public virtual void Atacar()
    {
        Debug.Log("O inimigo atacou!");
    }
    public virtual void MostrarStatus()
    {
        Debug.Log($"Nome: {Name}.\n" +
            $"Vida: {Life}.");
    }
}

public class Fantasma : Inimigo
{
    public Fantasma(string name, int life) : base(name, life)
    {

    }

    public override void Atacar()
    {
        Debug.Log("Fantasma assustou o jogador!");
    }
}

public class Zumbi : Inimigo
{
    public Zumbi(string name, int life) : base(name, life)
    {

    }

    public override void Atacar()
    {
        Debug.Log("Zumbi deu uma mordida!");
    }
}

public class TheButcher : Inimigo
{
    public TheButcher(string name, int life) : base(name, life)
    {

    }

    public override void Atacar()
    {
        Debug.Log("The Butcher atacou com o machado!");
    }
}