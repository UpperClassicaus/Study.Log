using UnityEngine;

public class TEnemyHealthAndDamage : MonoBehaviour
{
    public float vidaEnemy = 100f;
    bool morreu = false;

    public void Dano(float dano)
    {
        if (morreu)
            return;

        vidaEnemy -= dano;

        if (vidaEnemy <= 0f)
        {
            morreu = true;
            Morrer();
        }
    }

    void Morrer()
    {
        Debug.Log("morreu");

        GetComponent<TEnemyAI>().Parar();
        Destroy(GameObject.Find("TPlayerEnemyCollision").GetComponent<TPlayerDamage>());
    }
}
