using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;

public class EntidadVida : MonoBehaviour
{
    [Header("Configuración de Vida")]
    public float vidaMaxima = 3f;
    public float vidaActual;

    [Header("Referencias Visuales")]
    public List<SpriteRenderer> iconosCorazones;
    public SpriteRenderer spritePersonaje;
    private Animator anim;

    [Header("Sonidos")]
    public AudioSource altavoz;
    public AudioClip sonidoDano;
    public AudioClip sonidoCurar;
    public AudioClip sonidoMuerte;

    private bool muerto = false;
    private Coroutine corrutinaParpadeo;

    void Start()
    {
        vidaActual = vidaMaxima;
        anim = GetComponent<Animator>();
        ActualizarInterfaz();
    }

    public void TomarDano(float cantidad)
    {
        // Evitamos procesar daño si la entidad ya ha iniciado el proceso de muerte
        if (muerto) return;

        vidaActual -= cantidad;
        ActualizarInterfaz();

        if (vidaActual > 0)
        {
            // Feedback de daño: sonido y reinicio de la corrutina de parpadeo visual
            if (altavoz != null && sonidoDano != null) altavoz.PlayOneShot(sonidoDano);
            if (corrutinaParpadeo != null) StopCoroutine(corrutinaParpadeo);
            corrutinaParpadeo = StartCoroutine(EfectoParpadeo());
        }
        else
        {
            // Si la vida llega a cero, detenemos efectos temporales e iniciamos secuencia de muerte
            if (corrutinaParpadeo != null) StopCoroutine(corrutinaParpadeo);
            StartCoroutine(ProcesoMuerte());
        }
    }

    private IEnumerator ProcesoMuerte()
    {
        muerto = true;

        if (altavoz != null && sonidoMuerte != null) altavoz.PlayOneShot(sonidoMuerte);

        if (spritePersonaje != null) spritePersonaje.enabled = true;

        // Deshabilitamos el control del jugador y reseteamos físicas para evitar movimiento post-mortem
        MovimientoMontaro mov = GetComponent<MovimientoMontaro>();
        if (mov != null) mov.enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        if (anim != null) anim.SetTrigger("Muerte");

        // Pausa táctica antes de reiniciar el nivel para permitir ver la animación y oír el sonido
        yield return new WaitForSeconds(1.5f);

        // Limpieza de datos estáticos antes de recargar la escena
        ColeccionableGema.ReiniciarContadorManual();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Curar(float cantidad)
    {
        if (muerto) return;
        vidaActual += cantidad;
        // Clamp del valor de vida para no exceder el máximo configurado
        if (vidaActual > vidaMaxima) vidaActual = vidaMaxima;
        ActualizarInterfaz();
        if (altavoz != null && sonidoCurar != null) altavoz.PlayOneShot(sonidoCurar);
    }

    public void ActualizarInterfaz()
    {
        if (iconosCorazones == null) return;

        // Gestión visual de la UI activando/desactivando iconos según el índice de vida actual
        for (int i = 0; i < iconosCorazones.Count; i++)
        {
            if (iconosCorazones[i] != null)
                iconosCorazones[i].gameObject.SetActive(i < vidaActual);
        }
    }

    IEnumerator EfectoParpadeo()
    {
        // Feedback visual de invulnerabilidad momentánea mediante parpadeo del SpriteRenderer
        for (int i = 0; i < 3; i++)
        {
            if (spritePersonaje != null) spritePersonaje.enabled = false;
            yield return new WaitForSeconds(0.1f);
            if (spritePersonaje != null) spritePersonaje.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }
        corrutinaParpadeo = null;
    }
}