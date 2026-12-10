using UnityEngine;

public class SCR_MG90_Piedra : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float aceleracion = 2f;
    [SerializeField] private float velocidadMaxima = 15f;

    [Header("Velocidad romper portón")]
    [SerializeField] private float velocidadRomper = 8f;

    private Rigidbody2D rb;
    private Vector2 direccionActual = Vector2.zero; // la piedra empieza quieta

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
    }

    public void CambiarSentido(Vector2 nuevaDireccion)
    {
        direccionActual = nuevaDireccion.normalized;
        rb.linearVelocity = Vector2.zero; //detiene la piedra antes de moverse
    }

    private void FixedUpdate()
    {
        if (direccionActual == Vector2.zero) 
        {
            return;
        }

        if (rb.linearVelocity.magnitude < velocidadMaxima)
        {
            rb.AddForce(direccionActual * aceleracion, ForceMode2D.Force);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        float velocidadImpacto = rb.linearVelocity.magnitude;

        if (collision.gameObject.CompareTag("Porton"))
        {
            if (velocidadImpacto >= velocidadParaRomper)
                collision.gameObject.GetComponent<SCR_MG90_Porton>()?.Romper();
            else
            {
                // Golpe débil: se queda pegada al portón y sonido leve
                rb.linearVelocity = Vector2.zero;
                direccionActual = Vector2.zero;
            }
        }
        else if (collision.gameObject.CompareTag("Pared"))
        {
            // Se queda fija contra la pared
            rb.linearVelocity = Vector2.zero;
            direccionActual = Vector2.zero;
            // Aquí: sonido + vibración según velocidadImpacto
        }
    }


}
