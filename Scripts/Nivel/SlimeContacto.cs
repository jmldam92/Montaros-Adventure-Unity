using UnityEngine;
using System.Collections;

public class SlimeContacto : MonoBehaviour
{
    private bool estaMuerto = false;
    public float danoAlJugador = 1f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Evitamos que el enemigo inflija daño si ya ha sido derrotado
        if (estaMuerto) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            // Acceso al sistema de vida del jugador tras detectar la colisión física
            EntidadVida vidaJugador = collision.gameObject.GetComponent<EntidadVida>();

            if (vidaJugador != null)
            {
                vidaJugador.TomarDano(danoAlJugador);
                Debug.Log("Slime mordió a Montaro. Vida actual: " + vidaJugador.vidaActual);
            }
        }
    }

    public void MorirDesdeAtaque()
    {
        // Control de estado para asegurar que la secuencia de muerte solo se dispare una vez
        if (!estaMuerto)
        {
            estaMuerto = true;
            StartCoroutine(EjecutarMuerte());
        }
    }

    IEnumerator EjecutarMuerte()
    {
        // Deshabilitamos la lógica de movimiento propia del enemigo
        SlimeScript mov = GetComponent<SlimeScript>();
        if (mov != null) mov.estaMuerto = true;

        // Desactivamos colisiones y físicas para que el enemigo no estorbe durante su desaparición
        GetComponent<Collider2D>().enabled = false;
        if (GetComponent<Rigidbody2D>() != null) GetComponent<Rigidbody2D>().simulated = false;

        // Reproducción de la animación de muerte antes de la limpieza del objeto
        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            anim.Play("SlimeMuere", 0, 0f);
        }

        // Tiempo de espera para que la animación se complete antes de destruir el objeto de la escena
        yield return new WaitForSeconds(0.6f);
        Destroy(gameObject);
    }
}