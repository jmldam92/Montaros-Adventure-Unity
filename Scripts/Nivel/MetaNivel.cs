using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MetaNivel : MonoBehaviour
{
    [Header("Configuracion")]
    public int gemasTotales = 25;
    public string nombreEscenaMenu = "MenuPrincipal";

    [Header("Referencias de la UI")]
    public GameObject panelVictoria;
    public TextMeshProUGUI textoContador;
    public TextMeshProUGUI textoMensaje;

    [Header("Sonidos de Meta")]
    public AudioClip sonidoVictoria;
    private AudioSource altavozMeta;

    private bool nivelCompletado = false;

    void Start()
    {
        if (panelVictoria != null) panelVictoria.SetActive(false);

        // Aseguramos la existencia de un componente AudioSource para el feedback sonoro
        altavozMeta = GetComponent<AudioSource>();
        if (altavozMeta == null) altavozMeta = gameObject.AddComponent<AudioSource>();

        // Permitimos que el sonido de victoria se escuche aunque el juego esté en pausa técnica
        altavozMeta.ignoreListenerPause = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Al entrar en contacto con la meta, disparamos la secuencia de finalización
        if (collision.CompareTag("Player") && !nivelCompletado)
        {
            PararMusicaYSuenaVictoria();
            MostrarVictoria(collision.gameObject);
        }
    }

    void PararMusicaYSuenaVictoria()
    {
        // Limpieza del hilo musical del nivel para dar prioridad al sonido de éxito
        GameObject musicaObjeto = GameObject.Find("MusicManager");
        if (musicaObjeto != null)
        {
            Destroy(musicaObjeto);
        }

        if (sonidoVictoria != null && altavozMeta != null)
        {
            altavozMeta.PlayOneShot(sonidoVictoria);
        }
    }

    void MostrarVictoria(GameObject jugador)
    {
        nivelCompletado = true;

        // Inmovilizamos al jugador y congelamos el tiempo para mostrar el panel de resultados
        jugador.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        Time.timeScale = 0f;

        if (panelVictoria != null) panelVictoria.SetActive(true);

        // Recuperamos el progreso final de los coleccionables para mostrarlo en la UI
        int actuales = ColeccionableGema.ObtenerGemasActuales();

        if (textoContador != null)
        {
            textoContador.text = "x " + actuales + " / " + gemasTotales;
        }

        if (textoMensaje != null)
        {
            textoMensaje.text = "Presiona cualquier tecla para volver al menú";
        }
    }

    void Update()
    {
        // Control de salida: una vez completado, cualquier tecla devuelve al usuario al menú
        if (nivelCompletado && Input.anyKeyDown)
        {
            Time.timeScale = 1f;
            ColeccionableGema.ReiniciarContadorManual();
            SceneManager.LoadScene(nombreEscenaMenu);
        }
    }
}