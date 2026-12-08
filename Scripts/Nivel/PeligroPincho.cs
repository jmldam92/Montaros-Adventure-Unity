using UnityEngine;

public class PeligroPincho : MonoBehaviour
{
    public float cantidadDano = 1f;
    public float fuerzaReboteHorizontal = 3f;
    public float fuerzaReboteVertical = 2f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Detectamos si el objeto que entra en contacto con las púas es el jugador
        if (collision.CompareTag("Player"))
        {
            EntidadVida sistemaVida = collision.GetComponent<EntidadVida>();

            if (sistemaVida != null)
            {
                // Aplicamos la reducción de salud a través del sistema de vida centralizado
                sistemaVida.TomarDano(cantidadDano);

                Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    // Calculamos la dirección opuesta al movimiento actual para el retroceso
                    float direccionRetroceso = (rb.linearVelocity.x >= 0) ? -1f : 1f;

                    // Reseteamos la velocidad para que el impulso de daño sea constante y predecible
                    rb.linearVelocity = Vector2.zero;

                    // Aplicamos una fuerza de tipo impulso para desplazar al jugador fuera del peligro
                    Vector2 fuerzaRetroceso = new Vector2(direccionRetroceso * fuerzaReboteHorizontal, fuerzaReboteVertical);
                    rb.AddForce(fuerzaRetroceso, ForceMode2D.Impulse);
                }
            }
        }
    }
}