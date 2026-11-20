using System.Collections;
using UnityEngine;

public class Maquina : MonoBehaviour
{
    public enum Estados
    {
        Verde,
        Amarelo,
        Vermelho
    }

    public Estados estadoAtual;

    [SerializeField] private Material materialVerde;
    [SerializeField] private Material materialAmarelo;
    [SerializeField] private Material materialVermelho;

    public bool trocarInfinitamente;

    void Start()
    {
        StartCoroutine(EstadosDoCubo());
    }

    void Update()
    {
        
    }

    IEnumerator EstadosDoCubo()
    {
        while (trocarInfinitamente)
        {
            if (estadoAtual == Estados.Verde)
            {
                GetComponent<Renderer>().material = materialVerde;
                estadoAtual = Estados.Amarelo;
            }

            yield return new WaitForSeconds(5f);

            if (estadoAtual == Estados.Amarelo)
            {
                GetComponent<Renderer>().material = materialAmarelo;
                estadoAtual = Estados.Vermelho;
            }

            yield return new WaitForSeconds(5f);

            if (estadoAtual == Estados.Vermelho)
            {
                GetComponent<Renderer>().material = materialVermelho;
                estadoAtual = Estados.Verde;
            }

            yield return new WaitForSeconds(5f);
        }
    }
}
