using UnityEngine;

public class SlimeScript : MonoBehaviour
{
    [Header("Referencias de Objetos")]
    public GameObject Montaro;

    [Header("Ajustes de Movimiento")]
    public float velocidad = 2.0f;
    public float rangoDeDeteccion = 5.0f;
    public float rangoDeAtaque = 1.0f;

    private Animator anim;
    public bool estaMuerto = false;

    void Start()
    {
        anim = GetComponent<Animator>();

        // Búsqueda automática del jugador por Tag si no se asignó manualmente en el Inspector
        if (Montaro == null)
        {
            Montaro = GameObject.FindWithTag("Player");

            if (Montaro == null)
            {
                Debug.LogError("El Slime no encuentra a Montaro.");
            }
        }
    }

    void Update()
    {
        // Salida temprana si el enemigo está muerto o faltan referencias críticas
        if (estaMuerto || Montaro == null || anim == null) return;

        // Prioridad a la animación de ataque: no se mueve mientras golpea
        if (anim.GetCurrentAnimatorStateInfo(0).IsName("SlimeAttack")) return;

        float distancia = Vector2.Distance(Montaro.transform.position, transform.position);

        // Lógica de "Flip" para que el Sprite siempre mire hacia la posición horizontal del jugador
        float direccionX = Montaro.transform.position.x - transform.position.x;
        transform.localScale = new Vector3(direccionX >= 0 ? -1f : 1f, 1f, 1f);

        if (distancia <= rangoDeAtaque)
        {
            // Transición inmediata al estado de ataque si el jugador está a corta distancia
            anim.SetBool("isWalking", false);
            anim.Play("SlimeAttack");
        }
        else if (distancia < rangoDeDeteccion)
        {
            // Persecución horizontal: el Slime se acerca al jugador usando MoveTowards
            anim.SetBool("isWalking", true);
            Vector3 objetivo = new Vector3(Montaro.transform.position.x, transform.position.y, transform.position.z);
            transform.position = Vector3.MoveTowards(transform.position, objetivo, velocidad * Time.deltaTime);
        }
        else
        {
            // Estado de reposo (Idle) si el jugador está fuera del rango de detección
            anim.SetBool("isWalking", false);
        }
    }
}