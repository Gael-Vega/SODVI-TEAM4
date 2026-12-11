
using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Fuentes de audio")]
    public AudioSource musicaJuego;
    public AudioSource musicaPausa;
    public AudioSource efectos;

    [Header("Musica de interfaz")]
    public AudioClip menuPrincipal;
    public AudioClip menuPausa;

    [Header("Musica de la cinematica inicial")]
    public AudioClip musicaCinematica;

    [Header("Musica de persecucion")]
    public AudioClip persecucionAscendente;
    public AudioClip persecucionLoop;

    [Header("Efectos de sonido")]
    public AudioClip sonidoMonedas;
    public AudioClip sonidoPeriodico;
    public AudioClip sonidoRaqueta;
    public AudioClip sonidoLata;
    public AudioClip sonidoClick;

    private Coroutine cambioMusica;
    private bool juegoPausado = false;

    private void Awake()
    {
        // Evita crear varios AudioManager.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // MUSICA DEL MENU PRINCIPAL
    public void ReproducirMenuPrincipal()
    {
        juegoPausado = false;
        musicaPausa.Stop();

        musicaJuego.Stop();
        musicaJuego.clip = menuPrincipal;
        musicaJuego.loop = true;
        musicaJuego.Play();
    }

    // MUSICA DE LA CINEMATICA INICIAL
    public void ReproducirCinematica()
    {
        if (musicaCinematica == null)
            return; // si no hay musica asignada, sigue la del menu

        juegoPausado = false;
        musicaPausa.Stop();

        if (cambioMusica != null)
            StopCoroutine(cambioMusica);

        musicaJuego.Stop();
        musicaJuego.clip = musicaCinematica;
        musicaJuego.loop = false;
        musicaJuego.Play();
    }

    // MUSICA DE LA PARTIDA
    public void ReproducirPersecucion()
    {
        juegoPausado = false;
        musicaPausa.Stop();

        if (cambioMusica != null)
            StopCoroutine(cambioMusica);

        musicaJuego.Stop();
        musicaJuego.clip = persecucionAscendente;
        musicaJuego.loop = false;
        musicaJuego.Play();

        cambioMusica = StartCoroutine(CambiarApersecucionLoop());
    }

    private IEnumerator CambiarApersecucionLoop()
    {
        // Espera a que termine la primera musica.
        while (musicaJuego.time<
               persecucionAscendente.length - 0.05f)
        {
            yield return null;
        }

// Si la partida esta pausada, espera.
while (juegoPausado)
{
    yield return null;
}

musicaJuego.clip = persecucionLoop;
musicaJuego.loop = true;
musicaJuego.Play();

cambioMusica = null;
    }

    // MUSICA DEL MENU DE PAUSA
    public void ReproducirMusicaPausa()
{
    juegoPausado = true;

    musicaJuego.Pause();

    musicaPausa.clip = menuPausa;
    musicaPausa.loop = true;
    musicaPausa.Play();
}

// REGRESAR A LA PARTIDA
public void ReanudarMusicaJuego()
{
    juegoPausado = false;

    musicaPausa.Stop();
    musicaJuego.UnPause();
}

// EFECTOS DE SONIDO
    private void Efecto(AudioClip clip)
    {
        if (efectos != null && clip != null)
            efectos.PlayOneShot(clip);
    }

    public void ReproducirMoneda() { Efecto(sonidoMonedas); }

    public void ReproducirPeriodico() { Efecto(sonidoPeriodico); }

    public void ReproducirRaqueta() { Efecto(sonidoRaqueta); }

    public void ReproducirLata() { Efecto(sonidoLata); }

    public void ReproducirClick() { Efecto(sonidoClick); }
}
