using UnityEngine;

public class Piquenique : MonoBehaviour
{
    const int frutasVermelhasNaCesta = 7;
    const int frutasAmarelasNaCesta = 5;
    const int frutasVerdesNaCesta = 9;

    void Start()
    {
        int quantidadeDeFrutasVermelhasComida = 3;
        int frutasVermelhasRestantes = ComerFrutasVermelhas(quantidadeDeFrutasVermelhasComida);
        Debug.Log("Você comeu " + quantidadeDeFrutasVermelhasComida + " frutas vermelhas " + "e sobrou " + frutasVermelhasRestantes + " frutas vermelhas.");

        int quantidadeDeFrutasAmarelasComida = 2;
        int frutasAmarelasRestantes = ComerFrutasAmarelas(quantidadeDeFrutasAmarelasComida);
        Debug.Log("Você comeu " + quantidadeDeFrutasAmarelasComida + " frutas amarelas " + "e sobrou " + frutasAmarelasRestantes + " frutas amarelas.");

        int quantidadeDeFrutasVerdesComida = 5;
        int frutasVerdesRestantes = ComerFrutasVerdes(quantidadeDeFrutasVerdesComida);
        Debug.Log("Você comeu " + quantidadeDeFrutasVerdesComida + " frutas verdes " + "e sobrou " + frutasVerdesRestantes + " frutas verdes.");

    }

    void Update()
    {

    }

    int ComerFrutasVermelhas(int quantidadeDeFrutasVermelhasComida)
    {
        return frutasVermelhasNaCesta - quantidadeDeFrutasVermelhasComida;
    }

    int ComerFrutasAmarelas(int quantidadeDeFrutasAmarelasComida)
    {
        return frutasAmarelasNaCesta - quantidadeDeFrutasAmarelasComida;
    }

    int ComerFrutasVerdes(int quantidadeDeFrutasVerdesComida)
    {
        return frutasVerdesNaCesta - quantidadeDeFrutasVerdesComida;
    }

}
