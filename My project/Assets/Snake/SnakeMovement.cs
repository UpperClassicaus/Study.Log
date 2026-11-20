using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SnakeMovement : MonoBehaviour
{
    private bool snakeAlive = true;

    private Vector3 snakePosition;
    private Vector3 snakeCurrentDirection;
    private Quaternion snakeCurrentRotation;

    void Start()
    {
        snakePosition = transform.position;
        snakeCurrentDirection = transform.forward;
        snakeCurrentRotation = transform.rotation;

        StartCoroutine(Move());
    }

    void Update()
    {
        if (Keyboard.current.wKey.wasPressedThisFrame && snakeCurrentDirection != transform.forward && snakeCurrentRotation != Quaternion.Euler(0f, 0f, 90f))
        {
            snakeCurrentDirection = transform.forward;
            snakeCurrentRotation = Quaternion.Euler(0f, 0f, 90f);
        }

        if (Keyboard.current.aKey.wasPressedThisFrame && snakeCurrentDirection != -transform.right && snakeCurrentRotation != Quaternion.Euler(-90f, 0f, 0f))
        {
            snakeCurrentDirection = -transform.right;
            snakeCurrentRotation = Quaternion.Euler(-90f, 0f, 0f);
        }

        if (Keyboard.current.sKey.wasPressedThisFrame && snakeCurrentDirection != -transform.forward && snakeCurrentRotation != Quaternion.Euler(0f, 0f, -90f))
        {
            snakeCurrentDirection = -transform.forward;
            snakeCurrentRotation = Quaternion.Euler(0f, 0f, -90f);
        }

        if (Keyboard.current.dKey.wasPressedThisFrame && snakeCurrentDirection != transform.right && snakeCurrentRotation != Quaternion.Euler(90f, 0f, 0f))
        {
            snakeCurrentDirection = transform.right;
            snakeCurrentRotation = Quaternion.Euler(90f, 0f, 0f);
        }
    }

    IEnumerator Move()
    {
        while (snakeAlive)
        {
            yield return new WaitForSeconds(0.5f);

            if (snakeCurrentRotation == Quaternion.Euler(0f, 0f, 90f))
            {
                transform.position = snakePosition;
                transform.forward = snakeCurrentDirection;
                transform.rotation = snakeCurrentRotation;
                snakePosition.z += 10f;
            }

            if (snakeCurrentRotation == Quaternion.Euler(0f, 0f, -90f))
            {
                transform.position = snakePosition;
                transform.forward = -snakeCurrentDirection;
                transform.rotation = snakeCurrentRotation;
                snakePosition.z -= 10f;
            }

            if (snakeCurrentRotation == Quaternion.Euler(90f, 0f, 0f))
            {
                transform.position = snakePosition;
                transform.right = snakeCurrentDirection;
                transform.rotation = snakeCurrentRotation;
                snakePosition.x += 10f;
            }

            if (snakeCurrentRotation == Quaternion.Euler(-90f, 0f, 0f))
            {
                transform.position = snakePosition;
                transform.right = -snakeCurrentDirection;
                transform.rotation = snakeCurrentRotation;
                snakePosition.x -= 10f;
            }
        }
    }
}
