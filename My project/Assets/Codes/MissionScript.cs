using UnityEngine;

public class MissionScript : MonoBehaviour
{
    public bool missaoConcluida = false;

    void Update()
    {
        if (GameManager.contador >= 10 && !missaoConcluida)
        {
            missaoConcluida = true;
            Debug.Log("Missão concluida!");
        }
    }
}
