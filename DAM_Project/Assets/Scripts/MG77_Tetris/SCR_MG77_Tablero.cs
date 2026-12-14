using UnityEngine;
using UnityEngine.UI;

public class SCR_MG77_ : MonoBehaviour
{
    public Sprite spriteCasilla;
    const int filas = 10;
    const int columnas = 6;
    string piezaSelec;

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

    public void OcuparCasilla(int fila, int columna)
    {
        //int fila = n / 6;
        //int columna = n % 6;

        tabla[fila, columna] = true;
    }

    public void SeleccionarPieza(string pieza)
    {
        piezaSelec = pieza;
        Debug.Log("Has pulsado la pieza " + pieza);
    }
    void Update()
    {

        //Comprueba cada casilla y la colorea si está ocupada
        for (int fila = 0; fila < filas; fila++)
        {
            for (int columna = 0; columna < columnas; columna++)
            {
                int indice = fila * columnas + columna;
                bool ocupada = tabla[fila, columna];

                if (ocupada)
                {
                    casillas[indice].sprite = spriteCasilla;
                    casillas[indice].color = Color.white;
                }
            }
        }

        if (!string.IsNullOrEmpty(piezaSelec))
        {
            switch (piezaSelec)
            {
                case "PT1":

                    Vector2Int[] casillasPieza = SCR_MG77_Piezas.Piezas[piezaSelec];

                    foreach (Vector2Int v in casillasPieza)
                    {
                        int columna = v.x + 2;
                        int fila = v.y + 6;

                        OcuparCasilla(fila, columna);
                    }

                    break;
            }

        }



    }
}

