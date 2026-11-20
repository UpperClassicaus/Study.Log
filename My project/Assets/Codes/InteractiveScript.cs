using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractiveScript : MonoBehaviour
{
    [SerializeField] Material materialDano;
    Renderer renderer;
    Material materialOriginal;

    public bool itemColetado = false;
    public bool jogadorDentroDoTrigger = false;
    public int quantidadeDeVida = 0;
    public bool dentroDoTrigger = false;

    void Start()
    {
        renderer = transform.parent.gameObject.GetComponent<Renderer>();
        materialOriginal = renderer.material;
    }

    void Update()
    {
        if (jogadorDentroDoTrigger && Keyboard.current.eKey.wasPressedThisFrame && !itemColetado)
        {
            quantidadeDeVida++;
            StartCoroutine(Dano());

            if (quantidadeDeVida >= 5)
            {
                itemColetado = true;
                GameManager.contador++;

                Debug.Log("Item coletado!");

                Destroy(transform.parent.gameObject);
            }
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jogadorDentroDoTrigger = true;
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jogadorDentroDoTrigger = false;
        }
    }

    IEnumerator Dano()
    {
        Renderer renderer = transform.parent.gameObject.GetComponent<Renderer>();

        renderer.material = materialDano;

        yield return new WaitForSeconds(0.1f);

        renderer.material = materialOriginal;
    }
}
