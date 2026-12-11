
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_EDITOR
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
#endif

public class GameOverManager : MonoBehaviour
{
    [Header("Panel Game Over")]
    public GameObject panelGameOver;

    [Header("Foto del refri segun como murio")]
    [Tooltip("La imagen del refri dentro del panel de Game Over.")]
    public Image fotoRefri;
    [Tooltip("Refri con la foto de la mosca quemada (muerte por raqueta).")]
    public Sprite refriQuemada;
    [Tooltip("Refri con la foto de la mosca aplastada (muerte por periodico).")]
    public Sprite refriAplastada;
    [Tooltip("Si se deja vacio, busca la mosca solo.")]
    public EfectosMosca mosca;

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

        PonerFotoRefri();

        panelGameOver.SetActive(true);

        // Detener la musica de persecucion
        // y reproducir la musica del menu principal.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ReproducirMenuPrincipal();
        }

        Time.timeScale = 0f;
    }

    // Raqueta -> foto de la mosca quemada; periodico -> foto de la mosca aplastada
    void PonerFotoRefri()
    {
        if (fotoRefri == null)
            return;

        if (mosca == null)
            mosca = FindFirstObjectByType<EfectosMosca>();

        if (mosca != null && mosca.Causa == EfectosMosca.CausaMuerte.Electrocutada)
        {
            if (refriQuemada != null)
                fotoRefri.sprite = refriQuemada;
        }
        else
        {
            if (refriAplastada != null)
                fotoRefri.sprite = refriAplastada;
        }
    }

#if UNITY_EDITOR
    // Llena las dos fotos del refri desde Refri.aseprite
    // (cuadro 0 = Quemada, cuadro 1 = Aplastada).
    void OnValidate()
    {
        if (Application.isPlaying || (refriQuemada != null && refriAplastada != null))
            return;

        EditorApplication.delayCall += () =>
        {
            if (this == null)
                return;

            Sprite[] cuadros = AssetDatabase
                .LoadAllAssetsAtPath("Assets/Sprites/Menu/Refri.aseprite")
                .OfType<Sprite>()
                .OrderBy(s => Numero(s.name))
                .ToArray();

            if (cuadros.Length >= 2)
            {
                if (refriQuemada == null) refriQuemada = cuadros[0];
                if (refriAplastada == null) refriAplastada = cuadros[1];
                EditorUtility.SetDirty(this);
                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
            }
        };
    }

    static int Numero(string nombre)
    {
        Match m = Regex.Match(nombre, @"(\d+)$");
        return m.Success ? int.Parse(m.Value) : 0;
    }
#endif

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



