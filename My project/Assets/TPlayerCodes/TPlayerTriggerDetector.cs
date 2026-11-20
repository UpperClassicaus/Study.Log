using UnityEngine;

public class TPlayerTrigger : MonoBehaviour
{
    // Atributos e referenciadores:
    private TPlayerController thePlayerController;

    void Start()
    {
        // Pegar componentes:
        thePlayerController = GetComponentInParent<TPlayerController>();
    }

    void Update()
    {

    }
    
    // Detectar o chão:
    private void OnTriggerEnter(Collider other)
    {
        thePlayerController.estaNoChao = true;
    }

    private void OnTriggerExit(Collider other)
    {
        thePlayerController.estaNoChao = false;
    }
}
