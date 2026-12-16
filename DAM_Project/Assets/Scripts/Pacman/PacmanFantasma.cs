using UnityEngine;
using System.Collections.Generic;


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
    public float rango = 14f;          // pasos maximos (por el pasillo) a los que ve a Pacman          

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
    bool persiguiendo;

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

        // 1) ¿hay un camino corto hasta Pacman? Entonces lo sigue (camino mas corto, no da vueltas)
        Vector2 haciaPacman = CaminoHastaPacman();
        persiguiendo = (haciaPacman != Vector2.zero);
        if (persiguiendo)
        {
            dir = haciaPacman;
            destino = transform.position + (Vector3)dir;
            return;
        }

        // 2) si no, vaga: elige una salida libre al azar (sin dar la vuelta salvo callejon)
        Vector2[] libres = new Vector2[4];
        int cuantas = 0;
        for (int i = 0; i < 4; i++)
        {
            if (dirs[i] == -dir) continue;
            Vector3 casilla = transform.position + (Vector3)dirs[i];
            if (HayMuro(casilla) || EsCeldaAjena(casilla)) continue;
            libres[cuantas] = dirs[i];
            cuantas++;
        }

        if (cuantas == 0) dir = -dir;
        else dir = libres[Random.Range(0, cuantas)];

        destino = transform.position + (Vector3)dir;
    }

    // Busqueda en anchura (BFS) por las casillas libres. Devuelve la primera direccion del camino
    // mas corto hasta Pacman, o Vector2.zero si esta a mas de "rango" pasos o no hay camino.
    Vector2 CaminoHastaPacman()
    {
        Vector2Int inicioCasilla = new Vector2Int(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
        Vector3 jp = juego.jugador.transform.position;
        Vector2Int meta = new Vector2Int(Mathf.RoundToInt(jp.x), Mathf.RoundToInt(jp.y));
        if (inicioCasilla == meta) return Vector2.zero;

        Vector2Int[] pasosPosibles = { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };
        Queue<Vector2Int> cola = new Queue<Vector2Int>();
        Dictionary<Vector2Int, int> distancia = new Dictionary<Vector2Int, int>();
        Dictionary<Vector2Int, Vector2Int> primera = new Dictionary<Vector2Int, Vector2Int>();

        cola.Enqueue(inicioCasilla);
        distancia[inicioCasilla] = 0;

        while (cola.Count > 0)
        {
            Vector2Int actual = cola.Dequeue();
            if (actual == meta) return new Vector2(primera[actual].x, primera[actual].y);
            if (distancia[actual] >= rango) continue;

            for (int i = 0; i < 4; i++)
            {
                Vector2Int vecina = actual + pasosPosibles[i];
                if (distancia.ContainsKey(vecina)) continue;
                Vector3 mundo = new Vector3(vecina.x, vecina.y, 0);
                if (HayMuro(mundo) || EsCeldaAjena(mundo)) continue;

                distancia[vecina] = distancia[actual] + 1;
                if (actual == inicioCasilla) primera[vecina] = pasosPosibles[i];
                else primera[vecina] = primera[actual];
                cola.Enqueue(vecina);
            }
        }
        return Vector2.zero;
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
            if (juego.celdas[i].color != color && juego.celdas[i].ContieneFantasma(casilla)) return true;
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
        // gestos: 0/1 = normal, 4/5 = persiguiendo (enfadado), 2/3 = sorprendido (encerrado, atrapado o huyendo)
        int gesto = 4;                                  // vagando: ojos entrecerrados
        if (modo == VAGA && persiguiendo) gesto = 0;    // te ha visto: enfadado
        if (modo != VAGA) gesto = 2;                    // sorprendido
        int cola = (int)(Time.time * 4) % 2;      // mueve la cola 4 veces por segundo
        dibujo.sprite = juego.DameSprite(colorMostrado, gesto + cola);
        Color c = Color.white;
        if (modo == ENCERRADO) c = c * 0.45f;     
        c.a = 1;
        if (modo == SE_VA) c.a = 1 - tiempo / 2.5f;
        dibujo.color = c;
    }
}
