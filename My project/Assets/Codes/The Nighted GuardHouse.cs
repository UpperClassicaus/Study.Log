using UnityEngine;

public class The_Nighted_GuardHouse : MonoBehaviour
{
    // Estados do jogador:
    bool temChave = false;
    bool estaDentroDaCabine = false;

    // Estados da guarita:
    bool temChaveNaGaveta = true;
    bool portasAbertas = true;
    bool cortinasAbertas = true;
    bool computadorLigado = false;
    bool estaUsandoAsCameras = false;
    int cameraAtual = 1;

    // ===== Start / Ações =====

    void Start()
    {
        Debug.Log("Bem-vindo ao seu primeiro turno da noite na guarita!\n" +
        "Objetivos do turno:\n" +
        " - Pegar a chave da cabine na gaveta.\n" +
        " - Ligar o computador para usar as câmeras e verificar placas de veículos.\n" +
        " - Atender o primeiro motorista e verificar o Papel-Chave.");
        EntrarNaCabine();
        PegarAChaveDaGaveta();
        FecharPortas();
        FecharCortinas();
        LigarOComputador();
        UsarAsCameras();

        switch (cameraAtual)
        {
            case 1:
                Debug.Log("Você está utilizando a câmera 1.\n");
                break;

            case 2:
                Debug.Log("Você está utilizando a câmera 2.\n");
                break;

            case 3:
                Debug.Log("Você está utilizando a câmera 3.\n");
                break;

            case 4:
                Debug.Log("Você está utilizando a câmera 4.\n");
                break;

            case 5:
                Debug.Log("Você está utilizando a câmera 5.\n");
                break;
        }

        PararDeUsarAsCameras();
        AbrirCortinas();

        Debug.Log("Você observa lá fora e avista um carro se aproximando da cabine.\n" +
            "E então percebe que algo não está normal...\n");

    }

    // ===== Cabine / Ações =====

    void EntrarNaCabine()
    {
        if (!estaDentroDaCabine && portasAbertas)
        {
            estaDentroDaCabine = true;

            Debug.Log("Você entrou na cabine.\n");
        }
    }

    void SairDaCabine()
    {
        if (estaDentroDaCabine && portasAbertas)
        {
            estaDentroDaCabine = false;

            Debug.Log("Você saiu da cabine.\n");
        }
    }

    // ===== Chave / Ações =====

    void PegarAChaveDaGaveta()
    {
        if (estaDentroDaCabine && !temChave && temChaveNaGaveta)
        {
            temChave = true;
            temChaveNaGaveta = false;

            Debug.Log("Você adquiriu a chave da cabine.\n");
        }
    }

    // ===== Portas / Ações =====

    void AbrirPortas()
    {
        if (!portasAbertas && temChave)
        {
            portasAbertas = true;

            Debug.Log("Você abriu as portas.\n");
        }
    }

    void FecharPortas()
    {
        if (portasAbertas && temChave)
        {
            portasAbertas = false;

            Debug.Log("Você fechou as portas.\n");
        }
    }

    // ===== Computador / Ações =====

    void LigarOComputador()
    {
        if (!computadorLigado && estaDentroDaCabine)
        {
            computadorLigado = true;

            Debug.Log("Você ligou o computador.\n");
        }
    }

    void DesligarOComputador()
    {
        if (computadorLigado && !estaUsandoAsCameras && estaDentroDaCabine)
        {
            computadorLigado = false;

            Debug.Log("Você desligou o computador.\n");
        }
    }

    // ===== Cortinas / Ações =====  

    void AbrirCortinas()
    {
        if (estaDentroDaCabine && !cortinasAbertas)
        {
            cortinasAbertas = true;

            Debug.Log("Você abriu as cortinas.\n");
        }
    }

    void FecharCortinas()
    {
        if (estaDentroDaCabine && cortinasAbertas)
        {
            cortinasAbertas = false;

            Debug.Log("Você fechou as cortinas.\n");
        }
    }

    // ===== Câmeras / Ações =====  

    void UsarAsCameras()
    {
        if (computadorLigado && !estaUsandoAsCameras && estaDentroDaCabine)
        {
            estaUsandoAsCameras = true;

            Debug.Log("Você começou a utilizar as câmeras.\n");
        }
    }

    void PararDeUsarAsCameras()
    {
        if (estaUsandoAsCameras && estaDentroDaCabine && computadorLigado)
        {
            estaUsandoAsCameras = false;

            Debug.Log("Você parou de utilizar as câmeras.\n");
        }
    }

    // ===== Update / Ações  =====

    void Update()
    {
        
    }
}

/* Estados da câmera:
Câmera 1 = Traseira;
Câmera 2 = Lado esquerdo;
Câmera 3 = Lado direito;
Câmera 4 = Muro esquerdo;
Câmera 5 = Muro direito.
*/