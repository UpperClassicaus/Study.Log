using UnityEngine;

public class AnotherACode : MonoBehaviour
{
    void Start()
    {
        // Desafio 01
        Debug.Log(Random.Range(1, 101));

        // Desafio 02
        int dado = Random.Range(1, 7);

        Debug.Log($"Lado do dado caído: {dado}.");

        // Desafio 03
        int moeda = Random.Range(1, 3);

        if (moeda == 1)
        {
            Debug.Log("Caiu cara!");
        }
        else
        {
            Debug.Log("Caiu coroa!");
        }

        // Desafio 04
        int vidaInimigo = Random.Range(80, 151);

        Debug.Log($"A vida do inimigo é: {vidaInimigo}.");

        // Desafio 05
        int direcao = Random.Range(0, 4);

        switch (direcao)
        {
            case 0:
                Debug.Log("Direção escolhida: Norte.");
                break;

            case 1:
                Debug.Log("Direção escolhida: Sul.");
                break;

            case 2:
                Debug.Log("Direção escolhida: Leste.");
                break;

            case 3:
                Debug.Log("Direção escolhida: Oeste.");
                break;
        }

        // Desafio 06
        string[] armas =
        {
            "Espada",
            "Lança",
            "Arco",
            "Machado"
        };

        int indiceArmas = Random.Range(0, armas.Length);

        Debug.Log($"Arma escolhida: {armas[indiceArmas]}.");

        // Desafio 07
        int danoRecebido = Random.Range(1, 100);

        if (danoRecebido <= 79)
        {
            Debug.Log("Ataque normal.");
        }
        else
        {
            Debug.Log("CRÍTICO!");
        }

        // Desafio 08 ULTIMO
        string[] primeiroNome =
        {
            "Sombrio",
            "Antigo",
            "Maldito",
            "Sagrado"
        };

        string[] segundoNome =
        {
            "Dragão",
            "Lobo",
            "Mago",
            "Rei"
        };

        int indicePrimeiroNome = Random.Range(0, primeiroNome.Length);
        int indiceSegundoNome = Random.Range(0, segundoNome.Length);

        Debug.Log($"{primeiroNome[indicePrimeiroNome]} {segundoNome[indiceSegundoNome]}.");

        // Desafio 09 BONUS
        string[] inimigo =
        {
            "Esqueleto",
            "Zumbi",
            "Bruxo",
            "Frankenstein",
            "Múmia"
        };

        string[] arma =
        {
            "Arco",
            "Espada amaldiçoada",
            "Soco inglês",
            "Luva do infinito",
            "Bastão espinhoso"
        };

        int indiceInimigo = Random.Range(0, inimigo.Length);
        int vida = Random.Range(100, 1001);
        int indiceArma = Random.Range(0, arma.Length);

        Debug.Log($"Inimigo: {inimigo[indiceInimigo]}.\n" +
            $"Vida: {vida}.\n" +
            $"Arma: {arma[indiceArma]}.\n");
    }

    void Update()
    {
        
    }
}
