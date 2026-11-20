using UnityEngine;
using System;

public class EventsSystem : MonoBehaviour
{
    public event Action usarChave;

    public bool temChave = true;
    public bool portaAberta = false;

    void Start()
    {
        usarChave += AbrirPorta;

        TentarAbrirPorta();
    }

    public void AbrirPorta()
    {
        if (temChave && !portaAberta)
        {
            portaAberta = true;

            Debug.Log("A porta agora está aberta.");
        }
        else
        {
            Debug.Log("Obtenha a chave para abrir a porta.");
        }
    }

    public void TentarAbrirPorta()
    {
        usarChave?.Invoke();
    }
}
