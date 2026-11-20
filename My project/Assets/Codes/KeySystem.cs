using UnityEngine;

public class KeySystem : MonoBehaviour
{
    void Start()
    {
        Key key = new Key("PORTA-001");

        key.MostrarCodigo();

        key.Codigo = "PORTA-???";

        key.MostrarCodigo();
    }

    void Update()
    {

    }
}

public class Key // não consegui colocar Chave pois dava erro dizendo que o globalnamespace já tinha esse nome
{
    private string codigo;

    public string Codigo
    {
        get { return codigo; }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                codigo = value;
            }
            else
            {
                Debug.Log("É necessário ao menos 1 caractere para o código.");
            }
        }
    }

    public Key(string codigo)
    {
        this.codigo = codigo;
    }

    public void MostrarCodigo()
    {
        Debug.Log(codigo);
    }
}