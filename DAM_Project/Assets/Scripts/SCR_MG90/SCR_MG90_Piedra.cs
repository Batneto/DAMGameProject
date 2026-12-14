using UnityEngine;

public class SCR_MG90_Piedra : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float aceleracion = 2f;
    [SerializeField] private float velocidadMaxima = 15f;
    [SerializeField] private AnimationCurve curvaAceleracion = AnimationCurve.Linear(0f, 1f, 1f, 1f);

    [Header("Velocidad romper portón")]
    [SerializeField] private float velocidadRomper = 8f;

    private Rigidbody2D rb;
    private Vector2 direccionActual = Vector2.zero; // la piedra empieza quieta
    private float ultimaVelocidad = 0f; // guarda la velocidad antes del impacto
    private float tiempoMoviendose = 0f; // tiempo en movimiento

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        rb.excludeLayers = LayerMask.GetMask("AguaTile"); //ignora los colliders de esta capa (el rio vaya)
    }

    public void CambiarSentido(Vector2 nuevaDireccion)  //Activar el monolito
    {
        direccionActual = nuevaDireccion.normalized;
        rb.linearVelocity = Vector2.zero; //detiene la piedra antes de moverse
        ultimaVelocidad = 0f;
        tiempoMoviendose = 0f; 
    }

    private void FixedUpdate()
    {
        //Verificar velocidad de la piedraa
        //Debug.Log($"Velocidad piedra: {ultimaVelocidad:F2}");

        // Guardamos la velocidad en cada paso de física, antes de que ocurra cualquier choque
        ultimaVelocidad = rb.linearVelocity.magnitude;

        if (direccionActual == Vector2.zero) 
        {
            return;
        }

        // Contador tiempo
        tiempoMoviendose += Time.fixedDeltaTime;

        if (rb.linearVelocity.magnitude < velocidadMaxima)
        {
            // Evalúa la curva en el tiempo actual y multiplica la aceleración
            float multiplicador = curvaAceleracion.Evaluate(tiempoMoviendose);
            rb.AddForce(direccionActual * aceleracion * multiplicador, ForceMode2D.Force);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Debug.Log($"Piedra choca con: {collision.gameObject.name} | Tag: [{collision.gameObject.tag}] | Layer: [{LayerMask.LayerToName(collision.gameObject.layer)}]");

        // Usamos la velocidad guardada en FixedUpdate (la de antes del choque)
        float velocidadImpacto = ultimaVelocidad;

        if (collision.gameObject.CompareTag("Porton"))
        {
            if (velocidadImpacto >= velocidadRomper)
            {
                collision.gameObject.GetComponent<SCR_MG90_Porton>()?.Romper();

                // Forzar que la piedra siga en la misma dirección con la velocidad que tenía
                Vector2 dir = direccionActual != Vector2.zero ? direccionActual : Vector2.up;
                rb.linearVelocity = dir * velocidadImpacto;
                direccionActual = dir; // por si acaso se había puesto a cero
            }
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