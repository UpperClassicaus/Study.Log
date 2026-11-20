using System.Collections;
using UnityEngine;

public class TPlayerHealthAndDamageSystem : MonoBehaviour
{
    public float vidaPlayer = 100f;
    bool morreu = false;

    public void Dano(float dano)
    {
        if (morreu)
            return;

        Debug.Log("Tomou dano!");
        vidaPlayer -= dano;

        if (vidaPlayer <= 0f)
        {
            morreu = true;
            StartCoroutine(Morrer());
        }
    }

    IEnumerator Morrer()
    {
        Rigidbody rb = GetComponent<Rigidbody>();

        Destroy(GetComponent<TPlayerController>());
        rb.constraints = RigidbodyConstraints.None;

        yield return new WaitForSeconds(5f);

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
}
