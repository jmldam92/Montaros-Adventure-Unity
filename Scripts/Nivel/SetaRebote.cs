using UnityEngine;

public class SetaRebote : MonoBehaviour
{
    public float primerSalto = 8f;
    public float saltosSiguientes = 14f;

    private int contadorBotes = 0;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Detectamos la colisión física con el jugador
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                // Reseteamos la velocidad vertical para asegurar que el impulso sea siempre consistente
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);

                // Implementación de lógica de salto progresivo según el número de rebotes consecutivos
                if (contadorBotes == 0)
                {
                    rb.AddForce(Vector2.up * primerSalto, ForceMode2D.Impulse);
                    contadorBotes++;
                }
                else
                {
                    // Incrementamos la fuerza en botes posteriores para mecánicas de plataformeo
                    rb.AddForce(Vector2.up * saltosSiguientes, ForceMode2D.Impulse);
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Espacio reservado para efectos o eventos al finalizar el contacto
        }
    }

    void Update()
    {
        // Sistema de seguridad: si el jugador se aleja lo suficiente, el contador de botes se reinicia
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
        {
            float distancia = Vector2.Distance(transform.position, jugador.transform.position);
            if (distancia > 3f)
            {
                contadorBotes = 0;
            }
        }
    }
}