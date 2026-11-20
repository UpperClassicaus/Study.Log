using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PongFunction : MonoBehaviour
{
    [SerializeField] private GameObject triggerPrefab;
    [SerializeField] private Transform pongGroup;
    [SerializeField] private Transform pong;

    void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            StartCoroutine(Ponger());
        }
    }

    IEnumerator Ponger()
    {
        GameObject trigger = Instantiate(triggerPrefab, pong.position + pong.forward + new Vector3(0f, 1.5f, 0f), Quaternion.Euler(-90f, -45f, 0f), pongGroup);

        yield return new WaitForSeconds(0.5f);

        Destroy(trigger);
    }
}
