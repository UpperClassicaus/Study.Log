using UnityEngine;
using UnityEngine.InputSystem;

public class TPlayerController : MonoBehaviour
{
    // Atributos e referenciadores:
    private Rigidbody rigidBody;
    [SerializeField] private float velocidade = 5f;
    [SerializeField] private float forcaImpulso = 5;
    public bool estaNoChao;

    // Descobrir movimentos:
    Vector3 tecladoDirecaoInput;
    Vector3 puloInput;

    void Start()
    {
        // Pegar componentes:
        rigidBody = GetComponent<Rigidbody>();

        // Congelar constraints:
        rigidBody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
    {
        // Zerar movimentos:
        tecladoDirecaoInput = Vector3.zero;
        puloInput = Vector3.zero;

        if (Keyboard.current.shiftKey.IsPressed())
        {
            velocidade = 15f;
        }
        else
        {
            velocidade = 5f;
        }

        /// Movimento para frente:
        if (Keyboard.current.wKey.IsPressed())
        {
            tecladoDirecaoInput += transform.forward;
        }

        /// Movimento para o lado esquerdo:
        if (Keyboard.current.aKey.IsPressed())
        {
            tecladoDirecaoInput -= transform.right;
        }

        /// Movimento para tras:
        if (Keyboard.current.sKey.IsPressed())
        {
            tecladoDirecaoInput -= transform.forward;
        }

        /// Movimento para o lado direito:
        if (Keyboard.current.dKey.IsPressed())
        {
            tecladoDirecaoInput += transform.right;
        }

        /// Jogador não ficar rápido na diagonal:
        tecladoDirecaoInput = Vector3.ClampMagnitude(tecladoDirecaoInput, 1f);

        /// Movimento para cima:
        if (estaNoChao)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                puloInput = transform.up * forcaImpulso;
            }
        }
    }

    private void FixedUpdate()
    {
        // Mover com RigidBody:
        rigidBody.linearVelocity = new Vector3(tecladoDirecaoInput.x * velocidade, rigidBody.linearVelocity.y, tecladoDirecaoInput.z * velocidade);
        rigidBody.AddForce(puloInput, ForceMode.Impulse);
    }
}
