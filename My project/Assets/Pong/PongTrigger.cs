using UnityEngine;

public class PongTrigger : MonoBehaviour
{
    private Rigidbody ballRigidBody;
    private Transform ball;

    private float reboundForce = 50f;

    private Vector3 ballInput;

    void Start()
    {
        ballRigidBody = GameObject.Find("Ball").GetComponent<Rigidbody>();
        ball = GameObject.Find("Ball").transform;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            Debug.Log("Acertou!");

            ballInput = ball.up * reboundForce;

            ballRigidBody.AddForce(ballInput, ForceMode.Impulse);
        }
    }
}
