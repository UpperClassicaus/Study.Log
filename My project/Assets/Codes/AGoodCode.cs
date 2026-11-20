using UnityEngine;
using System.Collections.Generic;
using System;
public class AGoodCode : MonoBehaviour
{
    void Start()
    {
        // Desafio 01
        List<string> nomes = new()
        {
            "GoodBoy",
            "BadBoy",
            "GoodGirl",
            "BadGirl",
            "Cooler"
        };

        try
        {
            Debug.Log(nomes[10]);
        }
        catch
        {
            Debug.Log("Essa posição não existe.");
        }

        // Desafio 02
        int[] nums = new int[3];

        nums[0] = 1;
        nums[1] = 2;
        nums[2] = 3;

        foreach (int num in nums)
        {
            Debug.Log(num);
        }

        try
        {
            Debug.Log(nums[3]);
        }
        catch
        {
            Debug.Log("Essa índice não existe.");
        }

        // Desafio 03
        int num1 = 20;
        int num2 = 0;

        try
        {
            int divisao = num1 / num2;

            Debug.Log(divisao);
        }
        catch
        {
            Debug.Log("Não foi possivel fazer essa divisão.");
        }

        // Desafio 04
        int numAleatorio = UnityEngine.Random.Range(1, 11);

        try
        {
            if (numAleatorio >= 5)
            {
                Debug.Log("Número alto!");
            }
            else
            {
                Debug.Log("Número baixo!");
            }
        }
        catch
        {

        }

        // ou

        /*
        try
        {
            if (numAleatorio >= 5)
            {
                Debug.Log("Número alto!");
            }
        }
        catch
        {
            if (numAleatorio < 5)
            {
                Debug.Log("Número baixo!");
            }
        }
        */

        // Desafio 05
        DateTime now = DateTime.Now;

        try
        {
            string formatacaoNow = now.ToString("dd/MM/yyyy");
            Debug.Log($"Dia/Mês/Ano: {formatacaoNow}");

            string newFormatacaoNow = now.ToString("HH/mm/ss");
            Debug.Log($"Hora/Minuto/Segundo: {newFormatacaoNow}");
        }
        catch
        {
            Debug.Log("Erro: 404");
        }

        // ou

        /*
        try
        {
            Debug.Log(now);
        }
        catch
        {
            Debug.Log("Erro: 404");
        }
        */

        // Desafio 06
        try
        {
            MostrarData();
        }
        catch
        {
            Debug.Log("Erro: 18818");
        }

        // Desafio 07
        List<string> frutas = new()
        {
            "Banana.",
            "Maçâ.",
            "Uva."
        };

        foreach (string mostrarFrutas in frutas)
        {
            Debug.Log($"Todas as frutas: {mostrarFrutas}");
        }

        try
        {
            Debug.Log(frutas[5]);
        }
        catch
        {
            Debug.Log("Posição inexistente.");
        }

        // Desafio 08
        int[,] matrizDeFrutas =
        {
            {2, 4},
            {3, 5}
        };

        foreach (int everyThing  in matrizDeFrutas)
        {
            Debug.Log($"Frutas: {everyThing}");
        }

        try
        {
            Debug.Log(matrizDeFrutas[8,9]);
        }
        catch
        {
            Debug.Log("Error.");
        }

        // Desafio 09
        List<string> mochila = new()
        {
            "Poção",
            "Livro",
            "Papel-Chave"
        };

        try
        {
            Debug.Log(mochila[5]);
        }
        catch (Exception erro)
        {
            Debug.Log(erro.Message);
        }

        // Desafio 10 ULTIMO
        List<string> newNames = new()
        {
            "Protocol00",
            "Protocol01",
            "Protocol02",
            "Protocol03",
            "Protocol04"
        };

        int numerosTotalmenteAleatorios = UnityEngine.Random.Range(100, 1001);

        DateTime otherNewTime = DateTime.Now;

        foreach (string name in newNames)
        {
            Debug.Log($"Nomes: {name}");
        }

        Debug.Log(numerosTotalmenteAleatorios);

        Debug.Log(otherNewTime.Date);

        try
        {
            Debug.Log(newNames[7]);
        }
        catch
        {
            Debug.Log("Protocol Fail.");
        }
    }

    void MostrarData()
    {
        DateTime newNow = DateTime.Now;

        Debug.Log(newNow.Date);
    }

    void Update()
    {
        
    }
}
