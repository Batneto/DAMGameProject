using UnityEngine;

// Pacman. Se mueve con la fisica de Unity (Rigidbody2D) y detecta cosas con triggers.
public class PacmanJugador : MonoBehaviour
{
    public PacmanJuego juego;
    public float velocidad = 5f;
    public float casilla = 1f;       // tamaño de una casilla del mapa (1 = lo normal)

    Rigidbody2D rb;
    Vector3 inicio;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        inicio = transform.position;
    }

    // Centra un valor en la casilla mas cercana. Se calcula respecto al punto de inicio de Pacman,
    // asi funciona aunque hayas movido el mapa (por ejemplo a x = 12.5).
    float Centrar(float valor, float origen)
    {
        return Mathf.Round((valor - origen) / casilla) * casilla + origen;
    }

    void FixedUpdate()
    {
        // teclas directas (no depende de los ejes "Horizontal"/"Vertical")
        float h = 0;
        float v = 0;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) h = -1;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) h = 1;
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) v = -1;
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) v = 1;

        // solo se mueve en una direccion a la vez; al cambiar nos centramos en la casilla
        if (h != 0)
        {
            rb.position = new Vector2(rb.position.x, Centrar(rb.position.y, inicio.y));
            rb.linearVelocity = new Vector2(h * velocidad, 0);
        }
        else if (v != 0)
        {
            rb.position = new Vector2(Centrar(rb.position.x, inicio.x), rb.position.y);
            rb.linearVelocity = new Vector2(0, v * velocidad);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    public void Recolocar()
    {
        rb.position = inicio;
        transform.position = inicio;
        rb.linearVelocity = Vector2.zero;
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Fantasma"))
        {
            juego.Morir();
        }
        else if (otro.CompareTag("Punto"))
        {
            Destroy(otro.gameObject);
            juego.SumarPuntos(10);
        }
    }

    // El boton solo se pulsa si pasas POR ENCIMA (casi en el centro)
    void OnTriggerStay2D(Collider2D otro)
    {
        if (otro.CompareTag("Boton") && Vector2.Distance(transform.position, otro.transform.position) < 0.25f)
        {
            otro.GetComponentInParent<PacmanCelda>().PulsarBoton();
        }
    }
}