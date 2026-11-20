using UnityEngine;

public class MovimentoTiro : MonoBehaviour
{
    private float tiroVelocity = 10f;
    private TEnemyHealthAndDamage enemyLife;
    private GameObject enemy;

    private Vector3 tiroMove;

    void Start()
    {
        tiroMove = transform.position;

        enemy = GameObject.Find("TEnemy");
        enemyLife = enemy.GetComponent<TEnemyHealthAndDamage>();
    }

    void Update()
    {
        tiroMove += -transform.forward * tiroVelocity * Time.deltaTime;
        transform.position = tiroMove;
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            enemyLife.Dano(100f);
        }
    }
}
