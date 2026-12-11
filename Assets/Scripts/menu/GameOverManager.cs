
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("Panel Game Over")]
    public GameObject panelGameOver;

    [Header("Escenas")]
    public string nombreEscenaMenu = "MenuPrincipal";

    private bool juegoTerminado = false;

    void Start()
    {
        // Ocultar el menu al comenzar
        panelGameOver.SetActive(false);

        // Asegurar que el tiempo este activo
        Time.timeScale = 1f;
    }

    public void MostrarGameOver()
    {
        if (juegoTerminado) return;

        juegoTerminado = true;

        panelGameOver.SetActive(true);

        // Detener la musica de persecucion
        // y reproducir la musica del menu principal.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ReproducirMenuPrincipal();
        }

        Time.timeScale = 0f;
    }

    public void Reintentar()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirClick();

        // Reactivar el tiempo
        Time.timeScale = 1f;

        // Recargar la escena actual
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void IrMenuPrincipal()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirClick();

        // Reactivar el tiempo
        Time.timeScale = 1f;

        // Cargar el menu principal
        SceneManager.LoadScene(nombreEscenaMenu);
    }

    public void Salir()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirClick();

        // Reactivar el tiempo
        Time.timeScale = 1f;

        // Cerrar el juego
        Application.Quit();

        Debug.Log("Saliendo del juego");
    }
}



