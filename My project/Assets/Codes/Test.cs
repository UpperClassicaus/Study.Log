using System;
using UnityEngine;

public class Test : MonoBehaviour
{
    string nome = "UpperClassicau";
    int idade = 12;
    bool eProgramador = true;

    void Start()
    {

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

        if (idade >= 18)
        {
            Debug.Log("Aprovadissimo!");
        }

        else if (idade >= 12)
        {
            Debug.Log("Aprovado!");
        }

        else
        {
            Debug.Log("Não Aprovado!");
        }

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

        if (eProgramador)
        {
            Debug.Log("Convidado!");
        }

        else if (!eProgramador)
        {
            Debug.Log("Não convidado!");
        }
        else
        {
            Debug.Log("COMO VOCÊ OBTEVE ESSA RESPOSTA?");
        }

        // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

    }

    void Update()
    {
        
    }
}
