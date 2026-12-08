using UnityEngine;

public class MovimientoMontaro : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float Speed = 5f;
    public float JumpForce = 350f;

    private Rigidbody2D rb2d;
    private Animator anim;
    private float horizontal;
    private bool grounded;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Captura de la entrada horizontal (A/D o Flechas)
        horizontal = Input.GetAxisRaw("Horizontal");

        // Gestión del "Flip" del personaje mediante la escala del transform
        if (horizontal < 0.0f) transform.localScale = new Vector3(-1.0f, 1.0f, 1.0f);
        else if (horizontal > 0.0f) transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);

        // Control de parámetros del Animator para la transición a la animación de correr
        if (anim != null) anim.SetBool("running", horizontal != 0.0f);

        // Detección de suelo mediante un Raycast corto hacia abajo desde el centro del objeto
        grounded = Physics2D.Raycast(transform.position, Vector2.down, 0.25f);

        // Lógica de salto: reseteamos la velocidad vertical antes de aplicar el impulso
        if (Input.GetKeyDown(KeyCode.W) && grounded)
        {
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, 0);
            rb2d.AddForce(Vector2.up * JumpForce);
        }

        // Ejecución forzada de la animación de ataque al pulsar la tecla de combate
        if (Input.GetKeyDown(KeyCode.K) && anim != null)
        {
            anim.Play("MontaroAttack", 0, 0f);
        }
    }

    private void FixedUpdate()
    {
        // Aplicación del movimiento horizontal dentro del ciclo de físicas para mayor estabilidad
        rb2d.linearVelocity = new Vector2(horizontal * Speed, rb2d.linearVelocity.y);
    }
}