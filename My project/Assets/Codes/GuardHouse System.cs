using UnityEngine;

public class GuardHouseSystem: MonoBehaviour
{
    void Start()
    {

    }

    void Update()
    {

    }
}

public class GuardHouse
{
    // Atributos:
    private string nomeDoVigilante;
    private bool portaPrincipalAberta;
    private bool energiaLigada;
    private int quantidadeCamerasFuncionando = 4;

    // Construtor:
    public GuardHouse(string nomeDoVigilante, bool portaPrincipalAberta, bool energiaLigada)
    {
        this.nomeDoVigilante = nomeDoVigilante;
        this.portaPrincipalAberta = portaPrincipalAberta;
        this.energiaLigada = energiaLigada;
    }

    // Métodos:
    public void AbrirPortaPrincipal()
    {
        portaPrincipalAberta = true;

        Debug.Log($"{nomeDoVigilante} abriu a porta principal.");
    }

    public void FecharPortaPrincipal()
    {
        portaPrincipalAberta = false;

        Debug.Log($"{nomeDoVigilante} fechou a porta principal.");
    }
    public void DesligarEnergia()
    {
        energiaLigada = false;

        Debug.Log($"{nomeDoVigilante} desligou a energia.");
    }

    public void LigarEnergia()
    {
        energiaLigada = true;

        Debug.Log($"{nomeDoVigilante} ligou a energia.");
    }

    public void MostrarStatus()
    {
        string estadoDaPorta = portaPrincipalAberta ? "Aberta" : "Fechada";
        string estadoDaEnergia = energiaLigada ? "Ligada" : "Desligada";

        Debug.Log($"Nome do vigilante: {nomeDoVigilante}.\n" +
            $"Estado da porta principal: {estadoDaPorta}.\n" +
            $"Estado da energia: {estadoDaEnergia}.\n" +
            $"Quantidade de câmeras funcionando: {quantidadeCamerasFuncionando}.");
    }
}