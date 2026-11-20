using UnityEngine;
using UnityEngine.InputSystem;

public class PauseSystem : MonoBehaviour
{
    public bool pausado = false;

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (pausado)
            {
                Despausar();
            }
            else
            {
                Pausar();
            }
        }
    }

    public void Pausar()
    {
        pausado = true;
        Time.timeScale = 0f;

        Debug.Log("Jogo pausado!");
    }

    public void Despausar()
    {
        pausado = false;
        Time.timeScale = 1f;

        Debug.Log("Jogo despausado!");
    }
}
