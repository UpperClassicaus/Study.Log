using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class ACode : MonoBehaviour
{

    void Start()
    {
        // Array:
        int[] num0 = new int[5];

        // Matriz:
        int[,] num1 =
        {
            {1, 2, 3},
            {4, 5, 6},
            {7, 8, 9}
        };

        for (int linhaDoNum1 = 0; linhaDoNum1 < 3; linhaDoNum1++)
        {
            for (int colunaDoNum1 = 0; colunaDoNum1 < 3; colunaDoNum1++)
            {
                Debug.Log(num1[linhaDoNum1, colunaDoNum1]);
            }
        }

        //  Foreach:

        foreach (int tudo in num1)
        {
            Debug.Log(tudo);
        }
    }

    void Update()
    {
        
    }
}
