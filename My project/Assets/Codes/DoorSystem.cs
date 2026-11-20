using UnityEngine;
using UnityEngine.InputSystem;

public class DoorSystem : MonoBehaviour
{
    public AudioSource audiosource;

    public float anguloAberto = -96f;
    public float velocidade = 50f;
    public bool audioTocou = false;
    public bool portaAbriu = false;

    private float anguloAtual = 0;

    void Start()
    {

    }

    void Update()
    {
        if (Keyboard.current.bKey.wasPressedThisFrame && !portaAbriu)
        {
            AbrirPorta();
        }
    }

    public void AbrirPorta()
    {
        if (anguloAberto <= anguloAtual)
        {
            if (!audioTocou)
            {
                audiosource.Play();
                audioTocou = true;
            }

            portaAbriu = true;

            float giro = velocidade * Time.deltaTime;

            transform.Rotate(0, -giro, 0);

            anguloAtual -= giro;
        }
    }
}
