using UnityEngine;
using UnityEngine.InputSystem;

public class Collect : MonoBehaviour
{
    private GameObject bala;
    private Tiro tiro;

    public bool podeColetar = false;

    void Start()
    {
        bala = transform.parent.gameObject;

        tiro = GameObject.Find("Ponta").GetComponent<Tiro>();
    }

    void Update()
    {
        Debug.Log(Keyboard.current.eKey.wasPressedThisFrame);

        if (Keyboard.current.eKey.wasPressedThisFrame && podeColetar)
        {
            Debug.Log("Coletou a bala.");

            tiro.contemABala = true;
            Destroy(bala);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            podeColetar = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            podeColetar = false;
        }
    }
}
