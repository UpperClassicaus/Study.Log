using System;
using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Enemy : MonoBehaviour
{
    public EnemyData dados;

    void Start()
    {
        
    }

    void Update()
    {
        receberDano += Atacar;

        if (dados.vida == 0)
        {
            Debug.Log("Você morreu!");
        }
    }

    public abstract void Atacar();

    public event Action receberDano;

    public void TomarDano()
    {
        receberDano?.Invoke();
    }
}

public class EnemyZumbi : Enemy
{
    public override void Atacar()
    {
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            double danoRecebido = dados.vida - dados.dano;
            Debug.Log($"Vida perdida: {danoRecebido}");
        }
    }
}
