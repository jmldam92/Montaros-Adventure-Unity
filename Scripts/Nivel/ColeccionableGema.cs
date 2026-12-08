using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ColeccionableGema : MonoBehaviour
{
    [Header("Conexión Visual")]
    public TextMeshPro textoDelContador;
    // Variables estáticas para mantener el conteo y el estado del logro entre diferentes instancias
    private static int gemasTotales = 0;
    private static bool yaHizoEfecto25 = false;

    [Header("Ajustes de Flotación")]
    public float amplitud = 0.05f;
    public float frecuencia = 1f;
    private Vector3 posicionInicial;

    [Header("Efecto Logro (25 Gemas)")]
    public string nombreImagenUI = "IconoGema";
    private Image imagenGemaUI;
    public AudioClip sonido25Gemas;

    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    private bool recogida = false;

    void Start()
    {
        posicionInicial = transform.position;
        // Inicialización de referencias a componentes locales del objeto
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        // Búsqueda dinámica del elemento de la interfaz de usuario por nombre
        GameObject objetoUI = GameObject.Find(nombreImagenUI);
        if (objetoUI != null) imagenGemaUI = objetoUI.GetComponent<Image>();

        if (textoDelContador != null) textoDelContador.text = "x" + gemasTotales;
    }

    void Update()
    {
        if (!recogida)
        {
            // Movimiento sinusoidal para crear un efecto visual de flotación suave
            float nuevaY = posicionInicial.y + Mathf.Sin(Time.time * frecuencia) * amplitud;
            transform.position = new Vector3(posicionInicial.x, nuevaY, posicionInicial.z);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verificación de colisión con el jugador y control para evitar múltiples recolecciones
        if (collision.CompareTag("Player") && !recogida)
        {
            recogida = true;
            gemasTotales++;

            if (textoDelContador != null) textoDelContador.text = "x" + gemasTotales;

            // Comprobación de condición para activar el evento especial de progreso
            if (gemasTotales >= 25 && !yaHizoEfecto25) EfectoLogro25();

            if (audioSource != null) audioSource.Play();

            // Desactivamos la parte visual y física antes de destruir para permitir que termine el sonido
            spriteRenderer.enabled = false;
            col.enabled = false;
            Destroy(gameObject, 1f);
        }
    }

    void EfectoLogro25()
    {
        yaHizoEfecto25 = true;
        if (imagenGemaUI != null)
        {
            // Feedback visual en la UI: cambio de color y escalado al alcanzar el hito
            imagenGemaUI.color = Color.yellow;
            imagenGemaUI.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
        }
        if (audioSource != null && sonido25Gemas != null) audioSource.PlayOneShot(sonido25Gemas);
    }

    public static int ObtenerGemasActuales()
    {
        return gemasTotales;
    }

    public static void ReiniciarContadorManual()
    {
        // Método útil para reinicio de niveles o nueva partida
        gemasTotales = 0;
        yaHizoEfecto25 = false;
    }
}