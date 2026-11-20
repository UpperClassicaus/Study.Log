using UnityEngine;

public class CheckPointSystem : MonoBehaviour
{
    public SaveSystem saveSystem;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            saveSystem.Save();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        enabled = false;
    }
}
