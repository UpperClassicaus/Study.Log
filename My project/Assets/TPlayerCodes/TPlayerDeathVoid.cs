using UnityEngine;

public class TPlayerDeathVoid : MonoBehaviour
{
    TPlayerHealthAndDamageSystem damage;
    private GameObject player;

    void Start()
    {
        player = GameObject.Find("TPlayer");

        damage = player.GetComponent<TPlayerHealthAndDamageSystem>();
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        damage.Dano(100f);
    }
}
