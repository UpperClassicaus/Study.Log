using System;
using UnityEngine;

public class AnotherTest : MonoBehaviour
{
    bool playerInteligente = true;
    bool temChave = true;
    bool portaAberta = false;
    bool podeEntrarNaSala = false;

    void Start()
    {
        if (playerInteligente && temChave)
        {
            portaAberta = true;

            if (portaAberta)
            {
                Debug.Log("A porta está aberta.");

                podeEntrarNaSala = true;

                if (podeEntrarNaSala)
                {
                    Debug.Log("Agora você pode entrar na sala.");
                }
            }
        }
        else if (!playerInteligente && temChave)
        {
            if (!portaAberta)
            {
                Debug.Log("A porta não está aberta.");

                if (!podeEntrarNaSala)
                {
                    Debug.Log("Você ainda não pode entrar na sala por ser burro demais para abrir uma porta.");
                }
            }
        }
        else if (playerInteligente && !temChave)
        {
            if (!temChave)
            {
                Debug.Log("A porta não está aberta.");

                if (!podeEntrarNaSala)
                {
                    Debug.Log("Você ainda não pode entrar na sala por não ter uma chave para abrir a porta.");
                }
            }
        }
        else
        {
            if (!portaAberta)
            {
                Debug.Log("A porta não está aberta.");

                if (!podeEntrarNaSala)
                {
                    Debug.Log("Você ainda não pode entrar na sala por ser burro demais para abrir uma porta e não ter uma chave para abrir a porta.");
                }
            }
        }

        

        if (portaAberta && podeEntrarNaSala)
        {
            Debug.Log("Você sucessivamente entrou na sala!");
        }
        else
        {
            Debug.Log("Você não conseguiu entrar na sala.");
        }
    }

    void Update()
    {

    }
}
