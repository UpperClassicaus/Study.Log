 using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class ScriptTest : MonoBehaviour
{
    void Start()
    {
        /*
        // Jogadores

        List<string> nomesDosJogadores = new List<string>();

        nomesDosJogadores.Add("Carlos");
        nomesDosJogadores.Add("LittleBoy");
        nomesDosJogadores.Add("Morthen");
        nomesDosJogadores.Add("Truther");
        nomesDosJogadores.Add("Gambler");

        // Citar todos os jogadores
        foreach (string nomesJogadores in nomesDosJogadores)
        {
            Debug.Log($"Todos os jogadores: {nomesJogadores}");
        }

        // Contar todos os jogadores
        Debug.Log($"Quantidade de jogadores cadastados: {nomesDosJogadores.Count}");

        // Mostrar os nomes dos jogadores em maiusculo
        foreach (string nomesMaiusculos in nomesDosJogadores)
        {
            Debug.Log(nomesMaiusculos.ToUpper());
        }

        // Jogadores contem carlos ou não
        if (nomesDosJogadores.Contains("Carlos"))
        {
            Debug.Log("O jogador Carlos está cadastrado.");
        }
        else
        {
            Debug.Log("O jogador Carlos não está cadastrado.");
        }
        */

        /*
        List<string> itensInventario = new List<string>();

        itensInventario.Add("Espada");
        itensInventario.Add("Poção");
        itensInventario.Add("Escudo");
        itensInventario.Add("Arco");

        itensInventario.Remove("Espada");
        itensInventario.Remove("Poção");

        itensInventario.Add("Talismã");
        itensInventario.Add("Bússola");
        itensInventario.Add("Livro de mágia");

        foreach (string item in itensInventario)
        {
            Debug.Log($"O inventário possui: {item}");
        }

        Debug.Log($"Sobraram: {itensInventario.Count} itens no inventário");
        */

        /*
        int[] notas = new int[5];

        notas[0] = 2;
        notas[1] = 4;
        notas[2] = 6;
        notas[3] = 5;
        notas[4] = 9;

        foreach (int nota in notas)
        {
            Debug.Log(nota);
        }

        int soma = notas[0] + notas[1] + notas[2] + notas[3] + notas[4];

        Debug.Log($"A soma de todas as notas é de: {soma}");

        int media = soma / 5;

        Debug.Log($"A sua média é de: {media}");

        if (media >= 5)
        {
            Debug.Log("Você foi aprovado!");
        }
        else
        {
            Debug.Log("Você foi reprovado!");
        }
        */

        int[] notas = new int[50];

        for (int i = 0; i < notas.Length; i++)
        {
            notas[i] = i + 1;
        }

        foreach (int nota in notas)
        {
            Debug.Log(nota);
        }

        for (int soma = 0; soma < 1275; soma++)
        {
            soma = soma + 1;
        }
    }

    void Update()
    {
        
    }
}
