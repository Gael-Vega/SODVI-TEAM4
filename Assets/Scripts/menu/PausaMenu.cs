using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PausaMenu : MonoBehaviour
{
    public GameObject pausaPanel;
    public GameObject opcionesBoton;
    public GameObject primerBoton;

    private EfectosMosca mosca;

    private void Start()
    {
        mosca = FindFirstObjectByType<EfectosMosca>();
    }

    private void Update()
    {
        // Si la mosca ya perdio, no se puede abrir la pausa
        // (si no, al reanudar se quitaba el Game Over).
        if (mosca != null && mosca.PartidaTerminada && !pausaPanel.activeSelf)
            return;

        bool pulsarPausa = false;

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            pulsarPausa = true;
        }

        if (Gamepad.current != null &&
            Gamepad.current.startButton.wasPressedThisFrame)
        {
            pulsarPausa = true;
        }

        if (pausaPanel.activeSelf &&
            Gamepad.current != null &&
            Gamepad.current.buttonEast.wasPressedThisFrame)
        {
            ReanudarJuego();
            return;
        }

        if (pulsarPausa)
        {
            CambiarPausa();
        }

        // Recuperar la selección si el mando está conectado
        // y no hay ningún botón seleccionado.
        if (pausaPanel.activeSelf &&
            EventSystem.current != null &&
            EventSystem.current.currentSelectedGameObject == null &&
            Gamepad.current != null &&
            (Gamepad.current.leftStick.ReadValue().sqrMagnitude > 0.1f ||
             Gamepad.current.dpad.ReadValue().sqrMagnitude > 0.1f))
        {
            EventSystem.current.SetSelectedGameObject(primerBoton);
        }
    }

    public void CambiarPausa()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirClick();

        if (pausaPanel.activeSelf)
        {
            ReanudarJuego();
        }
        else
        {
            PausaJuego();
        }
    }

    public void PausaJuego()
    {
        if (mosca != null && mosca.PartidaTerminada)
            return;

        Time.timeScale = 0f;

        // Reproducir musica del menu de pausa.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ReproducirMusicaPausa();
        }

        opcionesBoton.SetActive(false);
        pausaPanel.SetActive(true);

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(primerBoton);
        }
    }

    public void ReanudarJuego()
    {
        Time.timeScale = 1f;

        // Detener musica de pausa y continuar la musica del juego.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ReanudarMusicaJuego();
        }

        opcionesBoton.SetActive(true);
        pausaPanel.SetActive(false);

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    public void ReiniciarJuego()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirClick();

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void SalirJuego()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirClick();

        Debug.Log("Cerrar juego");
        Application.Quit();
    }
}


