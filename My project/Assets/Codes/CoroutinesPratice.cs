using System.Collections;
using UnityEngine;

public class CoroutinesPratice : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(Decifrar("OLÁ"));
    }

    void Update()
    {
        
    }

    IEnumerator Decifrar(string palavra)
    {
        string resposta = "";

        foreach (char letra in palavra)
        {
            resposta += letra;

            Debug.Log(resposta);

            yield return new WaitForSeconds(0.5f);
        }
    }
}
