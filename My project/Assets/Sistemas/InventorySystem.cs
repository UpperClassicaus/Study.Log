using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventorySystem : MonoBehaviour
{
    // Inventário:
    List<TItem> inventario = new List<TItem>();

    // Sequência de itens que serão adicionados:
    string[] itens =
    {
        "Chave da cabine.",
        "Jornal velho.",
        "Rádio quebrado.",
        "Pilhas.",
        "Papel-chave amassado antigo."
    };

    /// Índice:
    int indice = 0;

    void Start()
    {
        // Ligar o método ao evento:
        colocarItem += AdicionarItem;
    }

    void Update()
    {
        // Clicar C para adicionar um novo item:
        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            colocarItem.Invoke();
            indice++;

            if (indice > 4)
            {
                Debug.Log("Inventário cheio!");
            }

            Debug.Log($"Item adicionado:{inventario[inventario.Count - 1].nomeDoItem}");
        }
    }

    public void AdicionarItem()
    {
        // Itens:
        TItem novoItem = new TItem();

        // Itens completos:
        novoItem.nomeDoItem = itens[indice];

        inventario.Add(novoItem);
    }

    // Evento de colocaro item no inventário:
    public event Action colocarItem;
}

public class TItem
{
    // Variável do nome do item:
    public string nomeDoItem;
}
