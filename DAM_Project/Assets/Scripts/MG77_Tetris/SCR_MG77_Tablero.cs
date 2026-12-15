using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class SCR_MG77_Tablero : MonoBehaviour
{
    bool juegoCompletado = false;
    public SCR_MG77_Victoria pantallaVictoria;
    public GameObject pantallaGameOver;

    private SCR_MG77_UsosPieza usosPieza;

    [Header("Sprites casillas")]
    public Sprite spriteCasilla;
    public Sprite superposicion;

    [Header("Huecos del game over")]
    public Sprite[] spritesFantasma;
    public float vel = 4f; //4 fps

    [Header("Sonidos")]
    public AudioClip mover;
    public AudioClip colocar;
    public AudioClip sonidoGameOver;
    public AudioSource audioSource;

    [System.Serializable]
    public class PiezaInicial
    {
        public string nombrePieza;
        public Vector2Int posicion;
    }
    
    [Header("Piezas iniciales")]
    public PiezaInicial[] piezasIniciales;

    const int filas = 10;
    const int columnas = 6;
    string piezaSelec;
    Vector2Int posInicial;

    bool[,] huecosGameover = new bool[filas, columnas];
    bool gameOver = false;
    float tiempoInicioGameOver;

    bool[,] tabla = new bool[filas, columnas]; //Un array de 10 filas x 6 columnas que dará instrucciones a las casillas de la UI. Es como una tabla vacía de 10x6 en la que puedes escribir ints
    Image[] casillas = new Image[filas * columnas]; //Conexión con el grid UI de 60 casillas


    void Start()
    {

        for (int i = 0; i < casillas.Length; i++)
        {
            casillas[i] = transform.GetChild(i).GetComponent<Image>(); //Recoge las 60 imagenes de casillas
        }

        if(piezasIniciales != null)
        {
            foreach(PiezaInicial pi in piezasIniciales)
            {
                foreach (Vector2Int v in SCR_MG77_Piezas.Piezas[pi.nombrePieza])
                {
                    int f = v.y + pi.posicion.y;
                    int c = v.x + pi.posicion.x;
                    if (EnRango(f, c))
                    {
                        tabla[f,c] = true;
                    }
                    else
                    {
                        Debug.LogWarning("Pieza inicial fuera de rango: " + pi.nombrePieza);
                    }
                }
            }
        }
    }

    public void SeleccionarPieza(string pieza, SCR_MG77_UsosPieza uso)
    {
        if (juegoCompletado || gameOver) return;
        if (uso == null || uso.usosRestantes <= 0) return;

        piezaSelec = pieza;
        usosPieza = uso;
        posInicial = new Vector2Int(2, 6);
        EventSystem.current.SetSelectedGameObject(null); // limpia la selección
        Debug.Log("Has pulsado la pieza " + pieza);
    }

    //Comprueba que una casilla esté dentro de la tabla
    bool EnRango(int fila, int columna) =>
       fila >= 0 && fila < filas && columna >= 0 && columna < columnas;

    bool PosicionValida(Vector2Int pos)
    {
        foreach (Vector2Int v in SCR_MG77_Piezas.Piezas[piezaSelec])
        {
            int f = v.y + pos.y;
            int c = v.x + pos.x;
            if (!EnRango(f, c)) return false;
            if (tabla[f, c]) return false;   // no solapar con piezas ya colocadas
        }

        return true;
    }

    //Comprueba que la pieza entera no se sale del tablero
    bool EnRangoPieza(Vector2Int pos)
    {
        foreach (Vector2Int v in SCR_MG77_Piezas.Piezas[piezaSelec])
        {
            int f = v.y + pos.y;
            int c = v.x + pos.x;
            if (!EnRango(f, c)) return false;
        }
        return true;
    }

    public void ColocarPieza()
    {
        if (!PosicionValida(posInicial)) return;

        foreach (Vector2Int v in SCR_MG77_Piezas.Piezas[piezaSelec])
        {
            tabla[v.y + posInicial.y, v.x + posInicial.x] = true;
        }

        usosPieza.restarUso();
        usosPieza = null;

        piezaSelec = null; // pieza ya fijada

        if (TableroCompleto())
        {
            Debug.Log("Te has pasado el minijuego!");
            Ganar();
            return;
        }

        if (HuecoGameOver(out bool[,] huecos))
        {
            GameOver(huecos);
        }

        audioSource.PlayOneShot(colocar);
    }

    void GameOver(bool[,] huecos)
    {
        if (gameOver) return;

        gameOver = true;
        huecosGameover = huecos;
        tiempoInicioGameOver = Time.time;
        pantallaGameOver.SetActive(true);
        audioSource.PlayOneShot(sonidoGameOver);
        Debug.Log("Game over...");

    }

    bool TableroCompleto()
    {
        //Recorre la matriz del tablero y si alguna posicion es false (no está ocupada) significa que hay huecos y no has ganado aun
        for (int fila = 0; fila < filas; fila++)
            for (int columna = 0; columna < columnas; columna++)
                if (!tabla[fila, columna])
                    return false;

        return true;
    }

    bool HuecoSePuedeCubrir(int fila, int columna)
    {
        if (tabla[fila, columna]) return true; //Si está ocupada devuelve true (no es un hueco)

        //Hay que probar todas las piezas para ver si alguna cabe en el hueco
        foreach (var kvp in SCR_MG77_Piezas.Piezas)
        {
            Vector2Int[] casillasPieza = kvp.Value;

            foreach (Vector2Int v in casillasPieza)
            {
                Vector2Int offset = new Vector2Int(columna - v.x, fila - v.y);

                //Comprobar que toda la pieza cabe en esa posición sin solaparse
                bool cabe = true;
                foreach (Vector2Int cas in casillasPieza)
                {
                    int f = cas.y + offset.y;
                    int col = cas.x + offset.x;
                    if (!EnRango(f, col) || tabla[f, col])
                    {
                        cabe = false;
                        break;
                    }
                }

                if (cabe) return true;
            }
        }

        return false;
    }

    bool HuecoGameOver(out bool[,] huecosGameover)
    {
        huecosGameover = new bool[filas, columnas];
        bool hayHuecos = false;

        for (int fila = 0; fila < filas; fila++)
        {
            for (int columna = 0; columna < columnas; columna++)
            {
                if (tabla[fila, columna]) continue;

                if (!HuecoSePuedeCubrir(fila, columna))
                {
                    huecosGameover[fila, columna] = true;
                    hayHuecos = true;
                }
            }
        }

        return hayHuecos;
    }

    void Update()
    {

#if UNITY_EDITOR
        if (Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.G))
            Ganar();
#endif

        if (!string.IsNullOrEmpty(piezaSelec))
        {
            Vector2Int mov = Vector2Int.zero; //Vector mov es la variable que almacena las coordenadas nuevas a las q se mueve la pieza

            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                mov.y -= 1;
                audioSource.PlayOneShot(mover);
            }
            if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            {
                mov.y += 1;
                audioSource.PlayOneShot(mover);
            } 
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            {
                mov.x -= 1;
                audioSource.PlayOneShot(mover);
            }
            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                mov.x += 1;
                audioSource.PlayOneShot(mover);
            }

            if (mov != Vector2Int.zero)
            {
                Vector2Int nuevaPos = posInicial + mov;

                if (EnRangoPieza(nuevaPos))
                    posInicial = nuevaPos;
            }

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
                ColocarPieza();
        }

        Dibujar();
    }

    void Dibujar()
    {

        // Copia del tablero persistente
        bool[,] piezasColocadas = (bool[,])tabla.Clone();

        // Copia del tablero para saber dónde está la pieza activa
        bool[,] piezaActiva = new bool[filas, columnas];

        int frame = 0;
        if (spritesFantasma != null && spritesFantasma.Length > 0)
        {
            float t = Time.time - tiempoInicioGameOver;
            frame = Mathf.FloorToInt(t * vel) % spritesFantasma.Length;
        }

        if (!string.IsNullOrEmpty(piezaSelec))
        {
            foreach (Vector2Int v in SCR_MG77_Piezas.Piezas[piezaSelec])
            {
                int fila = v.y + posInicial.y;
                int columna = v.x + posInicial.x;
                if (EnRango(fila, columna))
                    piezaActiva[fila, columna] = true;
            }
        }

        for (int fila = 0; fila < filas; fila++)

            for (int columna = 0; columna < columnas; columna++)
            {
                int idx = fila * columnas + columna;

                bool ocupadaTablero = piezasColocadas[fila, columna];
                bool ocupadaActiva = piezaActiva[fila, columna];

                if (huecosGameover[fila, columna])
                {
                    if (spritesFantasma != null && spritesFantasma.Length > 0)
                    {
                        casillas[idx].sprite = spritesFantasma[frame];
                    }
                    casillas[idx].color = Color.white;
                }
                else if (ocupadaTablero && ocupadaActiva)
                {
                    //Si la pieza activa está encima de una pieza colocada
                    casillas[idx].sprite = superposicion;
                    casillas[idx].color = Color.white;
                }
                else if (ocupadaTablero || ocupadaActiva)
                {
                    //Si la pieza activa está sobre casillas vacías
                    casillas[idx].sprite = spriteCasilla;
                    casillas[idx].color = Color.white;
                }
                else
                {
                    casillas[idx].color = new Color(1, 1, 1, 0);
                }
            }
    }

    public void Ganar()
    {
        if (juegoCompletado) return;
        juegoCompletado = true;
        pantallaVictoria.MostrarPantalla();
    }

    public void Reintentar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

