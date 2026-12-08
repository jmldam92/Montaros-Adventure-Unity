using UnityEngine;

public class ItemCorazon : MonoBehaviour
{
    public float cantidadCuracion = 1f;

    [Header("Ajustes de Flotación")]
    public float amplitud = 0.05f;
    public float frecuencia = 1f;
    private Vector3 posicionInicial;
    private bool recogida = false;

    void Start()
    {
        // Almacenamos la posición de origen para servir de base al movimiento sinusoidal
        posicionInicial = transform.position;
    }

    void Update()
    {
        if (!recogida)
        {
            // Efecto visual de flotación para hacer el objeto más llamativo en el escenario
            float nuevaY = posicionInicial.y + Mathf.Sin(Time.time * frecuencia) * amplitud;
            transform.position = new Vector3(posicionInicial.x, nuevaY, posicionInicial.z);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Comprobamos si el objeto que entra en el trigger es el jugador
        if (collision.CompareTag("Player") && !recogida)
        {
            // Intentamos obtener el componente de gestión de vida del jugador
            EntidadVida sistemaVida = collision.GetComponent<EntidadVida>();

            if (sistemaVida != null)
            {
                recogida = true;

                // Llamada al método de curación definido en la lógica de vida
                sistemaVida.Curar(cantidadCuracion);

                // Desactivamos componentes visuales y físicos antes de la destrucción definitiva
                GetComponent<SpriteRenderer>().enabled = false;
                GetComponent<Collider2D>().enabled = false;
                Destroy(gameObject, 0.1f);
            }
        }
    }
}