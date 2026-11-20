using UnityEngine;
using System;
public class AnotherACode02 : MonoBehaviour
{
    void Start()
    {
        // Parte 01

        // Exercício 01
        DateTime nowTime = DateTime.Now;

        Debug.Log(nowTime);

        // Exercício 02
        DateTime time = DateTime.Now;

        Debug.Log($"Ano: {time.Year}.\n" +
            $"Mês: {time.Month}.\n" +
            $"Dia: {time.Day}.");

        // Exercício 03
        Debug.Log($"Hora: {time.Hour}.\n" +
            $"Minuto: {time.Minute}.\n" +
            $"Segundo: {time.Second}.");

        // Exercício 04
        DateTime lancamento = new DateTime(2026, 08, 13);

        Debug.Log($"Lançamento do jogo: {lancamento}");

        // Exercício 05 ULTIMO
        DateTime dataFutura = new DateTime(2026, 07, 19);

        Debug.Log(dataFutura.AddDays(30));

        // Parte 02

        // Exercício 01
        DateTime hoje = new DateTime(2026, 07, 19);

        Debug.Log($"Daqui a 7 dias: {hoje.AddDays(7)}.");
        Debug.Log($"Daqui a 1 mês: {hoje.AddMonths(1)}."); // ou Debug.Log($"Daqui a 1 mês: {hoje.AddDays(30)}.");
        Debug.Log($"Daqui a 1 ano: {hoje.AddYears(1)}.");

        // Exercício 02
        DateTime ontem = hoje;

        Debug.Log($"Ontem: {ontem.AddDays(-1)}");

        // Exercício 03
        DateTime lancamentoComparacao = lancamento;

        if (DateTime.Now > lancamentoComparacao)
        {
            Debug.Log("O lançamento já passou.");
        }
        else
        {
            Debug.Log("Ainda vai lançar.");
        }

        // Exercício 04
        DateTime anoNovo = new DateTime(2027, 01, 01);
        DateTime agora = DateTime.Now;

        TimeSpan contagem = anoNovo - agora;

        Debug.Log($"Falta {contagem.Days} dias para o ano novo.");

        // Exercício 05 ULTIMO
        string dataAtual = DateTime.Now.ToString("dd/MM/yyyy");

        Debug.Log(dataAtual);
    }

    void Update()
    {
        
    }
}
