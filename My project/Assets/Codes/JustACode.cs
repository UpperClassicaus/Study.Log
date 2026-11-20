using UnityEngine;

public class FlorestEscape : MonoBehaviour
{
    bool temChave = false;
    bool portaAberta = false;
    int horario = 0;
    int bateriaLanterna = 100;
    const int HorarioPegarChave = 3;
    const int HorarioTentarEscapar = 6;
    const int LanternaConsumo = 10;

    void Start()
    {
        while(!portaAberta && bateriaLanterna > 0 && horario < HorarioTentarEscapar)
        {
            horario += 1;

            bateriaLanterna -= LanternaConsumo;

            if (horario == HorarioPegarChave)
            {
                PegarChaveDoChão();
            }

            if (horario == HorarioTentarEscapar)
            {
                TentarAbrirPorta();
            }

            Debug.Log($"Horário: {horario:D2}:00");
            Debug.Log($"Bateria da lanterna: {bateriaLanterna}%");
        }
    }
    
    void TentarAbrirPorta()
    {
        if (temChave)
        {
            portaAberta = true;

            Debug.Log("Você abriu a porta e conseguiu escapar do monstro sucessivamente!");
        }

        else
        {
            Debug.Log("Você tentou abrir a porta mas não conseguiu abri-lá.");
        }
    }

    void PegarChaveDoChão()
    {
        temChave = true;

        Debug.Log("Você adquiriu a chave da porta!");
    }

    void Update()
    {
        /*
for (int bateriaDaLanterna = 100; bateriaDaLanterna >= 0;  bateriaDaLanterna--)
{
    if (bateriaDaLanterna == 100)
    {
        Debug.Log("A bateria da lanterna está boa.");
    }

    else if (bateriaDaLanterna == 50)
    {
        Debug.Log("A bateria da lanterna está um pouco baixa.");
    }

    else if (bateriaDaLanterna == 25)
    {
        Debug.Log("A bateria da lanterna está em situação crítica!");
    }

    else if (bateriaDaLanterna == 0)
    {
        Debug.Log("A bateria da lanterna acabou!");
    }

    Debug.Log(bateriaDaLanterna + "%");
}
*/

        // ==========

        /*
        int resevatórioLitros = 0;

        while (resevatórioLitros < 100)
        {
            Debug.Log(resevatórioLitros);
            resevatórioLitros += 10;
        }

        Debug.Log("O tanque está cheio!");

        int metrosDaSaida = 0;

        while (metrosDaSaida < 50)
        {
            Debug.Log(metrosDaSaida);
            metrosDaSaida += 5;
        }

        Debug.Log("Você escapou!");

        int lanternaBateria = 100;

        while (lanternaBateria > 0)
        {
            Debug.Log(lanternaBateria + "%");
            lanternaBateria -= 5;

            if (lanternaBateria == 20)
            {
                Debug.Log("A bateria está fraca!");
            }

            else if (lanternaBateria == 0 )
            {
                Debug.Log("A lanterna apagou.");
            }

        }
        */

        // ==========

    }
}