using UnityEngine;

public class SistemaDeCameras : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}

public class Lanterna
{
    // Atributos:
    private bool ligada = false;
    private double bateria = 100;

    // Métodos:
    public void Ligar()
    {
        if (bateria <= 0)
        {
            return; // Não executará o método de ligar caso a bateria da lanterna estiver 0%
        }

        ligada = true;

        ConsumirBateria();
    }

    public void Desligar()
    {
        ligada = false;
    }

    public void ConsumirBateria()
    {
        if (ligada && bateria > 0)
        {
            bateria -= 0.5; // Diminuirá 0.5% de bateria da lanterna
        }
    }

    public void RecarregarBateria()
    {
        if (!ligada && bateria < 100)
        {
            bateria += 0.5; // Aumentará 0.5% de bateria da lanterna
        }
    }
}