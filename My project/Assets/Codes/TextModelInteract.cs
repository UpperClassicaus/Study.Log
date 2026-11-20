using UnityEngine;

public class TextModelInteract : MonoBehaviour
{
    public GameObject mensagem;

    void Start()
    {
        mensagem.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("ENTROU NA PORCARIA DO TRIGGER");
        mensagem.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("SAIU DA PORCARIA DO TRIGGER");
        mensagem.SetActive(false);
    }

    void Update()
    {
        
    }
}
