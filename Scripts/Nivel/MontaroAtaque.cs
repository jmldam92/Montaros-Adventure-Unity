using UnityEngine;

public class MontaroAtaque : MonoBehaviour
{
    public float dano = 25f;
    public float radioAtaque = 0.6f;
    public Transform puntoAtaque;
    public LayerMask capaEnemigos;

    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();

        // Validación de seguridad para asegurar que el origen del ataque está configurado
        if (puntoAtaque == null)
        {
            Debug.LogError("PuntoAtque sin asignar");
        }
    }

    void Update()
    {
        // Entrada de teclado para disparar el disparador (Trigger) de la animación de combate
        if (Input.GetKeyDown(KeyCode.K))
        {
            if (anim != null)
            {
                anim.SetTrigger("Atacar");
            }
        }
    }

    // Este método debe ser llamado desde un 'Animation Event' en el frame de impacto de la animación
    public void EjecutarDano()
    {
        if (puntoAtaque == null) return;

        Debug.Log("¡Evento de Animación ejecutado!");

        // Detección de colisiones circular para encontrar enemigos en el área de efecto
        Collider2D[] enemigos = Physics2D.OverlapCircleAll(puntoAtaque.position, radioAtaque, capaEnemigos);

        foreach (Collider2D col in enemigos)
        {
            // Búsqueda del componente de lógica del enemigo tanto en el objeto como en sus padres
            SlimeContacto script = col.GetComponent<SlimeContacto>();
            if (script == null) script = col.GetComponentInParent<SlimeContacto>();

            if (script != null)
            {
                Debug.Log("¡Golpe confirmado a: " + col.name + "!");
                // Llamada al método de eliminación del enemigo tras el impacto
                script.MorirDesdeAtaque();
            }
        }
    }

    // Visualización en el Editor de Unity para ajustar el rango de ataque de forma precisa
    void OnDrawGizmos()
    {
        if (puntoAtaque != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(puntoAtaque.position, radioAtaque);
        }
    }
}