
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
        // Evitar que se active varias veces
        if (juegoTerminado)
            return;

        juegoTerminado = true;

        // Mostrar el menu
        panelGameOver.SetActive(true);

        // Detener la partida
        Time.timeScale = 0f;
    }

    public void Reintentar()
    {
        // Reactivar el tiempo
        Time.timeScale = 1f;

        // Recargar la escena actual
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void IrMenuPrincipal()
    {
        // Reactivar el tiempo
        Time.timeScale = 1f;

        // Cargar el menu principal
        SceneManager.LoadScene(nombreEscenaMenu);
    }

    public void Salir()
    {
        // Reactivar el tiempo
        Time.timeScale = 1f;

        // Cerrar el juego
        Application.Quit();

        Debug.Log("Saliendo del juego");
    }
}


