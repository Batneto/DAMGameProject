using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SCR_MG77_ : MonoBehaviour
{
    public Sprite spriteCasilla;
    const int filas = 10;
    const int columnas = 6;
    string piezaSelec;
    Vector2Int posInicial;

    bool[,] tabla = new bool[filas, columnas]; //Un array de 10 filas x 6 columnas que dará instrucciones a las casillas de la UI. Es como una tabla vacía de 10x6 en la que puedes escribir ints

    Image[] casillas = new Image[filas * columnas]; //Conexión con el grid UI de 60 casillas

    void Start()
    {
        for (int i = 0; i < casillas.Length; i++)
        {
            casillas[i] = transform.GetChild(i).GetComponent<Image>(); // Recoge las 60 imagenes de casillas
        }

        //OcuparCasilla(22);
    }

    public void SeleccionarPieza(string pieza)
    {
        piezaSelec = pieza;
        posInicial = new Vector2Int(2, 6);
        EventSystem.current.SetSelectedGameObject(null); // limpia la selección
        Debug.Log("Has pulsado la pieza " + pieza);
    }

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

    public void ColocarPieza()
    {
        if (!PosicionValida(posInicial)) return;

        foreach (Vector2Int v in SCR_MG77_Piezas.Piezas[piezaSelec])
            tabla[v.y + posInicial.y, v.x + posInicial.x] = true;

        piezaSelec = null; // pieza ya fijada
    }

    void Update()
    {

        if (!string.IsNullOrEmpty(piezaSelec))
        {
            Vector2Int mov = Vector2Int.zero; //Vector mov es la variable que almacena las coordenadas nuevas a las q se mueve la pieza

            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) mov.y -= 1;
            if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) mov.y += 1;
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) mov.x -= 1;
            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) mov.x += 1;

            if (mov != Vector2Int.zero)
            {
                Vector2Int nuevaPos = posInicial + mov;
                if (PosicionValida(nuevaPos))
                {
                    posInicial = nuevaPos;
                }
            }

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            {
                ColocarPieza();
            }

            Dibujar();

        }

    }

    void Dibujar()
    {
        // Copia temporal del tablero
        bool[,] vista = (bool[,])tabla.Clone();

        if (!string.IsNullOrEmpty(piezaSelec))
        {
            foreach (Vector2Int v in SCR_MG77_Piezas.Piezas[piezaSelec])
            {
                int fila = v.y + posInicial.y;
                int columna = v.x + posInicial.x;
                if (EnRango(fila, columna))
                    vista[fila, columna] = true;
            }
        }

        for (int fila = 0; fila < filas; fila++)
            for (int columna = 0; columna < columnas; columna++)
            {
                int idx = fila * columnas + columna;
                if (vista[fila, columna])
                {
                    casillas[idx].sprite = spriteCasilla;
                    casillas[idx].color = Color.white;
                }
                else
                {
                    casillas[idx].color = new Color(1, 1, 1, 0);
                }
            }
    }
}

