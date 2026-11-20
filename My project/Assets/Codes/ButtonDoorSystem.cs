using UnityEngine;

public class ButtonDoorSystem : MonoBehaviour
{
    public AudioSource audiosource;

    public float anguloAberto = -96f;
    public float velocidade = 50f;
    public bool audioTocou = false;

    private float anguloAtual = 0;

    void Start()
    {

    }

    void Update()
    {
        Debug.Log($"Atual: {anguloAtual} | Aberto: {anguloAberto}");

        if (anguloAberto < anguloAtual)
        {
            if (!audioTocou)
            {
                audiosource.Play();
                audioTocou = true;
            }

            audiosource.Play();

            float giro = velocidade * Time.deltaTime;

            transform.Rotate(0, -giro, 0);

            anguloAtual -= giro;
        }
    }
}
