using UnityEngine;


public class PacmanFantasma : MonoBehaviour
{
    public const int VAGA = 0;        
    public const int ENCERRADO = 1;   
    public const int ATRAPADO = 2;    
    public const int SE_VA = 3;       

    public PacmanJuego juego;
    public int color;                
    public bool esImpostor;
    public float velocidad = 3f;
    public float rango = 6f;          

    [HideInInspector] public int modo;

    SpriteRenderer dibujo;
    Collider2D choque;
    Vector3 inicio;
    Vector3 destino;
    Vector2 dir;
    PacmanCelda celda;
    float tiempo;
    int colorMostrado;
    float tCambio;

    void Start()
    {
        dibujo = GetComponent<SpriteRenderer>();
        choque = GetComponent<Collider2D>();
        inicio = transform.position;
        Recolocar();
    }

    public void Recolocar()
    {
        modo = VAGA;
        celda = null;
        transform.position = inicio;
        destino = inicio;
        dir = Vector2.zero;
        choque.enabled = true;
        colorMostrado = color;
        if (esImpostor) colorMostrado = Random.Range(0, juego.fantasmas.Length);
        tCambio = 3f;
        gameObject.SetActive(true);
        Pintar();
    }

    public void Capturar(PacmanCelda c)
    {
        modo = ENCERRADO;
        celda = c;
        choque.enabled = false;          
    }

    public void Atrapar(PacmanCelda c)
    {
        modo = ATRAPADO;
        celda = c;
        tiempo = 0;
    }

    public void Irse()
    {
        if (celda != null && !celda.capturada) celda.Abrir();
        celda = null;
        modo = SE_VA;
        tiempo = 0;
        choque.enabled = false;
    }

    void Update()
    {
        if (modo == VAGA)
        {
            Mover();
            if (esImpostor) CambiarColor();
        }
        else if (modo == ENCERRADO)
        {
            transform.position = Vector3.MoveTowards(transform.position, celda.transform.position, 4 * Time.deltaTime);
        }
        else if (modo == ATRAPADO)
        {
            transform.position = Vector3.MoveTowards(transform.position, celda.transform.position, 4 * Time.deltaTime);
            tiempo = tiempo + Time.deltaTime;
            if (tiempo > 1.2f)
            {
                
                celda.Abrir();
                celda = null;
                modo = VAGA;
                destino = transform.position;
                dir = Vector2.zero;
            }
        }
        else if (modo == SE_VA)
        {
            tiempo = tiempo + Time.deltaTime;
            transform.position = transform.position + Vector3.up * 1.5f * Time.deltaTime;
            if (tiempo > 2.5f)
            {
                gameObject.SetActive(false);
                juego.Ganar();
            }
        }
        Pintar();
    }

    void Mover()
    {
        if (transform.position == destino)
        {
            ElegirDestino();
        }
        transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);
    }

    
    void ElegirDestino()
    {
        Vector2[] dirs = { Vector2.right, Vector2.up, Vector2.left, Vector2.down };
        Vector3 jp = juego.jugador.transform.position;
        bool persigue = Vector3.Distance(jp, transform.position) < rango;

        Vector2[] libres = new Vector2[4];
        int cuantas = 0;
        float mejorDistancia = 9999;
        Vector2 mejorDir = Vector2.zero;

        for (int i = 0; i < 4; i++)
        {
            if (dirs[i] == -dir) continue;                       
            Vector3 casilla = transform.position + (Vector3)dirs[i];
            if (HayMuro(casilla) || EsCeldaAjena(casilla)) continue;

            libres[cuantas] = dirs[i];
            cuantas++;
            float d = Vector3.Distance(casilla, jp);
            if (d < mejorDistancia)
            {
                mejorDistancia = d;
                mejorDir = dirs[i];
            }
        }

        if (cuantas == 0) dir = -dir;                            
        else if (persigue) dir = mejorDir;
        else dir = libres[Random.Range(0, cuantas)];

        destino = transform.position + (Vector3)dir;
    }

    
    bool HayMuro(Vector3 casilla)
    {
        Collider2D[] cosas = Physics2D.OverlapPointAll(casilla);
        for (int i = 0; i < cosas.Length; i++)
        {
            if (cosas[i].CompareTag("Muro")) return true;
        }
        return false;
    }

    
    bool EsCeldaAjena(Vector3 casilla)
    {
        if (esImpostor) return false;
        for (int i = 0; i < juego.celdas.Length; i++)
        {
            if (juego.celdas[i].color != color && juego.celdas[i].Contiene(casilla)) return true;
        }
        return false;
    }

    
    void CambiarColor()
    {
        tCambio = tCambio - Time.deltaTime;
        if (tCambio <= 0)
        {
            colorMostrado = Random.Range(0, juego.fantasmas.Length);
            tCambio = Random.Range(2f, 4f);
        }
    }

    void Pintar()
    {
        dibujo.sprite = juego.spritesFantasma[colorMostrado];   // cada color tiene su sprite
        Color c = Color.white;
        if (modo == ENCERRADO) c = c * 0.45f;     
        c.a = 1;
        if (modo == SE_VA) c.a = 1 - tiempo / 2.5f;
        dibujo.color = c;
    }
}
