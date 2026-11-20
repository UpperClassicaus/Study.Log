using UnityEngine;
using TMPro;

public class RayCastTest : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI texto;

    void Start()
    {

    }

    void Update()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit))
        {
            texto.text = hit.collider.gameObject.name;
        }
    }
}
