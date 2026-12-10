
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipalManager : MonoBehaviour
{
    [Header("Animacion")]
    public Animator animacionMosca;
    public float duracionIntro = 2f;

    [Header("Interfaz")]
    public GameObject panelInstrucciones;
    public GameObject botonesMenu;

    [Header("Escena del juego")]
    public string nombreEscenaJuego = "Juego";

    private bool iniciando = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (panelInstrucciones != null)
            panelInstrucciones.SetActive(false);

        // Reproducir musica del menu principal.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ReproducirMenuPrincipal();
        }
    }


    public void Jugar()
    {
        if (iniciando)
            return;

        iniciando = true;

        // Ocultar los botones
        if (botonesMenu != null)
        {
            botonesMenu.SetActive(false);
        }

        // Reproducir animacion de la mosca
        if (animacionMosca != null)
        {
            animacionMosca.SetTrigger("Iniciar");
        }

        StartCoroutine(CargarJuego());
    }

    IEnumerator CargarJuego()
    {
        yield return new WaitForSeconds(duracionIntro);

        Time.timeScale = 1f;

        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void MostrarInstrucciones()
    {
        panelInstrucciones.SetActive(true);
    }

    public void CerrarInstrucciones()
    {
        panelInstrucciones.SetActive(false);
    }

    public void Salir()
    {
        Application.Quit();

        Debug.Log("Cerrando juego");
    }
}


