using UnityEngine;

public class PraticeScript : MonoBehaviour
{
    void Start()
    {
        // Funcionários:
        Cracha cracha027 = new Cracha
        {
            Nome = "Relbert",
            Acesso = NivelDeAcesso.Vigilante,
            Numero = 027,
            Ativo = true
        };

        Cracha cracha036 = new Cracha
        {
            Nome = "Duspin",
            Acesso = NivelDeAcesso.Funcionario,
            Numero = 036,
            Ativo = true
        };

        Cracha cracha045 = new Cracha
        {
            Nome = "Dorlin",
            Acesso = NivelDeAcesso.Visita,
            Numero = 045,
            Ativo = false
        };

        // Funcionamento:
        Cracha[] crachas = { cracha027,  cracha036, cracha045 };

        foreach (Cracha cracha in  crachas)
        {
            // Técnicas:
            string verificarAtivacao = cracha.Ativo ? "Sim" : "Não";

            Debug.Log($"Nome: {cracha.Nome}\n" +
                $"Numero: {cracha.Numero:D3}\n" +
                $"Ativo: {verificarAtivacao}\n" +
                $"Nível de acesso: {cracha.Acesso}");

            switch (cracha.Acesso)
            {
                case NivelDeAcesso.Visita:
                    Debug.Log("Acesso à áreas públicas.");
                    break;

                case NivelDeAcesso.Funcionario:
                    Debug.Log("Acesso à áreas restritas.");
                    break;

                case NivelDeAcesso.Vigilante:
                    Debug.Log("Acesso à áreas totalmente privadas.");
                    break;

                case NivelDeAcesso.Diretor:
                    Debug.Log("Acesso à áreas confidenciais.");
                    break;
            }

            Debug.Log("-------------------------");
        }
    }

    void Update()
    {
        
    }

    enum NivelDeAcesso
    {
        // Acessos:
        Visita,
        Funcionario,
        Vigilante,
        Diretor
    }

    struct Cracha
    {
        // Atributos:
        public string Nome;
        public NivelDeAcesso Acesso;
        public int Numero;
        public bool Ativo;
    }
}