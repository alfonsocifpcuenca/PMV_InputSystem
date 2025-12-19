using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;
    private InputAction _moveAction;

    [SerializeField] private float _jumpForce;
    [SerializeField] private float _moveForce;
    [SerializeField] private float _maxVelocity;    

    private void Awake()
    {
        this._rigidbody2D = GetComponent<Rigidbody2D>();       
    }

    void Start()
    {
        // Nos suscribimos al evento OnJump del InputManager para saltar cuando el InputManager diga que hay que saltar
        InputManager.Instance.OnJump?.AddListener(HandleJump);

        // Obtenemos la referencia al valor de la acción Move del InputManager
        this._moveAction = InputManager.Instance.PlayerInput.actions["Move"];
    }

    private void Update()
    {
        // Obtenemos el valor de la acción Move del InputManager
        Vector2 moveInput = this._moveAction.ReadValue<Vector2>();

        // Aplicamos una fuerza en la dirección que corresponda (únicamente permitimos movimiento horizontal)
        this._rigidbody2D.AddForce(Vector2.right * moveInput.x);

        // Añadimos un límite a la velocidad
        if (this._rigidbody2D.velocity.magnitude > this._maxVelocity)
            this._rigidbody2D.velocity = this._rigidbody2D.velocity.normalized * this._maxVelocity;
    }

    private void HandleJump(InputAction.CallbackContext callbackContext)
    {
        // Solo actuamos cuando la acción está realizada 'performed'
        if (callbackContext.phase != InputActionPhase.Performed)
            return;

        // Añadimos una fuerza de salto
        this._rigidbody2D.AddForce(Vector2.up * this._jumpForce, ForceMode2D.Impulse);
    }

    private void OnDestroy()
    {
        // IMPORTANTE: Al destruir este objeto rompemos la referencia para evitar fugas de memoria
        InputManager.Instance.OnJump?.RemoveListener(HandleJump);
    }
}
