using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Data/Enemy Data")]

public class EnemyData : ScriptableObject
{
    public int vida = 100;
    public double dano = 20.0;
    public float velocidade = 10f;
}
