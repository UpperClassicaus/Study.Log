using UnityEngine;
using UnityEngine.InputSystem;

public class FlappyBirdMovement : MonoBehaviour
{
    private Rigidbody rigidBody;

    private float birdJump = 10f;

    private Vector3 birdMove;

    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        birdMove = Vector3.zero;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            birdMove += transform.up * birdJump;
        }
    }

    void FixedUpdate()
    {
        rigidBody.AddForce(birdMove, ForceMode.Impulse);
    }
}
