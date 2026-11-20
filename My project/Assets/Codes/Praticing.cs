using System.Collections.Generic;
using Unity.Jobs;
using UnityEditor;
using UnityEngine;
using static UnityEditor.Progress;

public class Praticing : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}

public class Item
{
    // Atributos:
    private string nome;
    private float peso;

    // Propriedades:
    public float Peso
    {
        get { return peso; }
        set
        {
            if (value >= 1.0f)
            {
                peso = value;
            }
            else
            {
                Debug.Log("O item é muito pequeno! Coloque-o no bolso.");
            }
        }
    }

    public string Nome
    {
        get { return nome; }
        set
        {
            nome = value;
        }
    }

    // Construtor:
    public Item(string nome, float peso)
    {
        Nome = nome;
        Peso = peso;
    }
}

public class Inventario
{
    // Listas:
    private List<Item> inventario = new();

    // Métodos:
    public void AdicionarItem(string nome, float peso)
    {
        inventario.Add(new Item(nome, peso));
    }

    public void RemoverItem(string  nome, float peso)
    {
        for (int remover = 0;  remover < inventario.Count; remover++)
        {
            if (inventario[remover] == null)
            {

            }
        }
    }
}