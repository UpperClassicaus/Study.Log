using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Tiro : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;

    public bool contemABala = false;

    void Update()
    {
        if (Keyboard.current.xKey.wasPressedThisFrame)
        {
            StartCoroutine(Atirar());
        }
    }

    IEnumerator Atirar()
    {
        if (contemABala)
        {
            contemABala = false;

            GameObject projectile = Instantiate(projectilePrefab, transform.position, transform.rotation);

            yield return new WaitForSeconds(10f);

            Destroy(projectile);
        }
    }
}
