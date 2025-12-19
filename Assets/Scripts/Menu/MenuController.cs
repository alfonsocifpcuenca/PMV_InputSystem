using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class MenuController : MonoBehaviour
{
    [SerializeField] private GameObject panelMenu;

    private void Start()
    {
        // Nos suscribimos al evento OnPause del InputManager
        InputManager.Instance.OnPause.AddListener(HandlePause);

        // Nos suscribimos al evento OnResume del InputManager
        InputManager.Instance.OnResume.AddListener(HandleResume);

        // Desactivamos el 'panelMenu' de entrada
        panelMenu.SetActive(false);
    }

    private void HandlePause(InputAction.CallbackContext context)
    {
        if (context.performed) 
            this.SetPauseState(true);
    }

    private void HandleResume(InputAction.CallbackContext context)
    {
        if (context.performed) 
            this.SetPauseState(false);
    }

    /// <summary>
    /// Establece el estado de pause/resume en el videojuego en función del parámetro
    /// </summary>
    /// <param name="isPaused"></param>
    public void SetPauseState(bool isPaused)
    {
        panelMenu.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;

        if (isPaused)
        {
            // Cambiamos el mapa de InputManager, pasamos a manejar el menú
            InputManager.Instance.SwitchMap("UI");

            // Establecemos el primer gameObject seleccionado para poder navegar por el menu
            EventSystem.current.SetSelectedGameObject(this.panelMenu.transform.GetChild(0)?.gameObject);
        }
        else
        {
            // Cambiamos el mapa del InputManager, pasamos a manejar al player
            InputManager.Instance.SwitchMap("Player");

            // Quitamos el objeto selected por defecto (opcional, pero buena práctica)
            EventSystem.current.SetSelectedGameObject(null);
        }
    }
      
    private void OnDestroy()
    {
        // IMPORTANTE: Al destruir este objeto rompemos las referencias para evitar fugas de memoria
        InputManager.Instance.OnPause?.RemoveListener(HandlePause);
        InputManager.Instance.OnResume?.RemoveListener(HandleResume);
    }
}
