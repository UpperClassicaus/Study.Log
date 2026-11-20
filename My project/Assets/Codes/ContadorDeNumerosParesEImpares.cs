using System;
using UnityEngine;

public class ContadorDeNumerosParesEImpares : MonoBehaviour
{

    int contadorPar = 0;
    int contadorImpar = 0;

    void Start()
    {
        for (int i = 1; i <= 100; i++)
        {
            if (i % 2 == 0)
            {
                contadorPar = contadorPar + 1;
            }
        }

        Debug.Log("Quantidade de números pares: " + contadorPar + ".");

        for (int i = 1; i <= 100; i++)
        {
            if (i % 2 != 0)
            {
                contadorImpar = contadorImpar + 1;
            }
        }

        Debug.Log("Quantidade de números ímpares: " + contadorImpar + ".");
    }

    void Update()
    {
        
    }
}
