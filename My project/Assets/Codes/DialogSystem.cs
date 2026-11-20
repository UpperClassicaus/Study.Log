using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogSystem : MonoBehaviour
{
    bool dialogar = false;

    void Start()
    {
        
    }

    void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame && !dialogar)
        {
            StartCoroutine(Dialogar());
        }
    }

    IEnumerator Dialogar()
    {
        dialogar = true;

        Debug.Log("Olá!");

        yield return new WaitUntil(() => Keyboard.current.gKey.wasPressedThisFrame);

        Debug.Log("Olá!");

        yield return new WaitUntil(() => Keyboard.current.gKey.wasPressedThisFrame);

        Debug.Log("Como você vai?");

        yield return new WaitUntil(() => Keyboard.current.gKey.wasPressedThisFrame);

        Debug.Log("Vou bem, e você?");

        yield return new WaitUntil(() => Keyboard.current.gKey.wasPressedThisFrame);

        Debug.Log("Também vou, você conseguiu terminar o trabalho?");

        yield return new WaitUntil(() => Keyboard.current.gKey.wasPressedThisFrame);

        Debug.Log("Sim, já consegui.");

        yield return new WaitUntil(() => Keyboard.current.gKey.wasPressedThisFrame);

        Debug.Log("Então tchau!");

        yield return new WaitUntil(() => Keyboard.current.gKey.wasPressedThisFrame);

        Debug.Log("Tchau!");

        dialogar = false;
    }

}
