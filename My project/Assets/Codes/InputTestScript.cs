using UnityEngine;
using UnityEngine.InputSystem;

public class InputTestScript : MonoBehaviour
{
    void Start()
    {

    }

    void Update()
    {
        foreach (var tecla in   Keyboard.current.allKeys)
        {
            if (tecla.wasPressedThisFrame)
            {
                Debug.Log($"Você pressionou {tecla.displayName}.");
            }
        }
    }
}
