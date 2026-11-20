using System;
using UnityEngine;

public class EventsPratice : MonoBehaviour
{
    public bool temChave = false;
    public bool portaAberta = false;

    void Start()
    {
        UsarChave += AbrirPorta;

        if (!temChave)
        {
            PegarChave();
        }



        if (temChave && !portaAberta)
        {
            Usar();
        }
    }

    void Update()
    {
        
    }

    public event Action UsarChave;

    public void PegarChave()
    {
        temChave = true;
    }

    public void Usar()
    {
        UsarChave?.Invoke();
    }

    public void AbrirPorta()
    {
        portaAberta = true;
    }
}
