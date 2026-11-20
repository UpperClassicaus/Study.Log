using UnityEngine;
using System.IO;

public class SaveSystem : MonoBehaviour
{
    public Transform mainCamera;
    public Transform player;
    public Transform enemy;

    public void Save()
    {
        SaveData dados = new SaveData();

        dados.rotacaoMainCamera = mainCamera.eulerAngles;

        dados.posicaoPlayer = player.position;
        dados.rotacaoPlayer = player.eulerAngles;

        dados.posicaoEnemy = enemy.position;
        dados.rotacaoEnemy = enemy.eulerAngles;

        string json = JsonUtility.ToJson(dados, true);
        string caminho = Application.persistentDataPath + "/save.json";

        File.WriteAllText(caminho, json);

        Debug.Log($"Jogo salvo em: {caminho}.");
    }

    public void Load()
    {
        string caminho = Application.persistentDataPath + "/save.json";

        if (File.Exists(caminho))
        {
            string json = File.ReadAllText(caminho);

            SaveData dados = JsonUtility.FromJson<SaveData>(json);

            mainCamera.eulerAngles = dados.rotacaoMainCamera;

            player.position = dados.posicaoPlayer;
            player.eulerAngles = dados.rotacaoPlayer;

            enemy.position = dados.posicaoEnemy;
            enemy.eulerAngles = dados.rotacaoEnemy;

            Debug.Log("Jogo carregado.");
        }
        else
        {
            Debug.Log("Sem salvamentos disponíveis.");
        }
    }
}
