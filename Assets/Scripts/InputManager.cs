using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

/// <summary>
/// InputManager
/// Se han mapeado tanto la entrada por teclado, mando y joystick
/// </summary>
[RequireComponent(typeof(PlayerInput))]
public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    private PlayerInput _playerInput;
    public PlayerInput PlayerInput { get { return this._playerInput; } }
    
    /// <summary>
    /// Implementamos el patrón Singleton para hacer accesible el InputManager desde toda la aplicación
    /// </summary>
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Instance._playerInput = GetComponent<PlayerInput>();
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Cambia el mapa de acciones por uno dado
    /// </summary>
    /// <param name="mapName"></param>
    public void SwitchMap(string mapName) => _playerInput.SwitchCurrentActionMap(mapName);

    // Eventos
    public UnityEvent<InputAction.CallbackContext> OnJump;
    public UnityEvent<InputAction.CallbackContext> OnPause;
    public UnityEvent<InputAction.CallbackContext> OnResume;

    // Invokers
    public void InvokeOnJump(InputAction.CallbackContext callbackContext) => OnJump?.Invoke(callbackContext);
    public void InvokeOnPause(InputAction.CallbackContext callbackContext) => OnPause?.Invoke(callbackContext);
    public void InvokeOnResume(InputAction.CallbackContext callbackContext) => OnResume?.Invoke(callbackContext);
}

