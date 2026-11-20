using UnityEngine;

public class TPlayerDamage : MonoBehaviour
{
    TPlayerHealthAndDamageSystem damage;

    void Start()
    {
        damage = transform.parent.GetComponent<TPlayerHealthAndDamageSystem>();
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            damage.Dano(100f);
        }
    }
}
