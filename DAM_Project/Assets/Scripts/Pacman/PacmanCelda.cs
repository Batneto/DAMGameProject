using UnityEngine;

// Una celda: dos puertas, un boton y una zona (trigger) por donde pasa el fantasma.
public class PacmanCelda : MonoBehaviour
{
    public int color;                 // 0 rojo, 1 cian, 2 naranja, 3 rosa
    public PacmanJuego juego;
    public GameObject puertaIzq;
    public GameObject puertaDer;
    public SpriteRenderer boton;

    // OPCIONAL: tus propios sprites. Si los dejas vacios, el script usa colores como antes.
    public Sprite botonApagado;
    public Sprite botonEncendido;
    public Sprite puertaAbierta;          // si esta vacio, la puerta abierta no se dibuja
    public Sprite puertaCerrada;

    public bool botonPulsado;
    public bool cerrada;
    public bool capturada;

    float tiempoCerrada;
    float espera;                         // tras abrirse, ignora fantasmas un momento

    void Start()
    {
        Abrir();
    }

    void Update()
    {
        if (espera > 0) espera = espera - Time.deltaTime;

        // si se queda cerrada 3 segundos sin capturar a nadie, se abre otra vez
        if (cerrada && !capturada)
        {
            tiempoCerrada = tiempoCerrada + Time.deltaTime;
            if (tiempoCerrada > 3f) Abrir();
        }
    }

    void PonerPuertas(bool cerrar)
    {
        cerrada = cerrar;
        tiempoCerrada = 0;
        puertaIzq.GetComponent<Collider2D>().enabled = cerrar;
        puertaDer.GetComponent<Collider2D>().enabled = cerrar;

        if (puertaCerrada != null)
        {
            // con tus sprites: cerrada = barrotes, abierta = otro sprite o nada
            SpriteRenderer izq = puertaIzq.GetComponent<SpriteRenderer>();
            SpriteRenderer der = puertaDer.GetComponent<SpriteRenderer>();
            Sprite s = puertaCerrada;
            if (!cerrar && puertaAbierta != null) s = puertaAbierta;
            izq.sprite = s;
            der.sprite = s;
            bool ver = cerrar || puertaAbierta != null;
            izq.enabled = ver;
            der.enabled = ver;
        }
        else
        {
            // sin sprites: barra fina abierta, cuadrado entero cerrada
            float ancho = 0.2f;
            if (cerrar) ancho = 1f;
            puertaIzq.transform.localScale = new Vector3(ancho, 1, 1);
            puertaDer.transform.localScale = new Vector3(ancho, 1, 1);
        }
    }

    // Abre las puertas. El boton NO se apaga: una vez pulsado se queda encendido.
    public void Abrir()
    {
        PonerPuertas(false);
        PintarBoton();
        espera = 2f;       // evita que el impostor vuelva a quedar atrapado nada mas salir
    }

    public void PulsarBoton()
    {
        botonPulsado = true;
        PintarBoton();
    }

    void PintarBoton()
    {
        if (botonApagado != null && botonEncendido != null)
        {
            // con tus sprites: se cambia el dibujo y no se tine
            if (botonPulsado) boton.sprite = botonEncendido;
            else boton.sprite = botonApagado;
            boton.color = Color.white;
        }
        else
        {
            Color c = juego.colores[color];
            if (!botonPulsado) c = c * 0.35f;    // apagado = mas oscuro
            c.a = 1;
            boton.color = c;
        }
    }

    // ¿esta esa posicion dentro de la celda (5 casillas)?
    public bool Contiene(Vector3 p)
    {
        return Mathf.Abs(p.y - transform.position.y) < 0.5f && Mathf.Abs(p.x - transform.position.x) < 2.5f;
    }

    // Unity llama a esto mientras algo esta dentro de la zona de la celda
    void OnTriggerStay2D(Collider2D otro)
    {
        if (!botonPulsado || cerrada || espera > 0) return;
        if (Contiene(juego.jugador.transform.position)) return;    // no cerramos con Pacman dentro

        PacmanFantasma f = otro.GetComponent<PacmanFantasma>();
        if (f == null || f.modo != PacmanFantasma.VAGA) return;

        PonerPuertas(true);
        if (f.esImpostor)
        {
            f.Atrapar(this);                 // el impostor se fuga solo
        }
        else if (f.color == color)
        {
            capturada = true;
            f.Capturar(this);
            juego.Capturado(color);
        }
    }
}
