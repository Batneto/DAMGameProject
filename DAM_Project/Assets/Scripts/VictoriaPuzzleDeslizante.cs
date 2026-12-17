using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoriaPuzzleDeslizante : MonoBehaviour
{
    //Referenciar todas las variables de las piezas, huecos, la variable de si se ha completado el puzzle correctamente y la imagen del puzzle completada 
    public Transform[] piezas;
    Vector3[] posicionCorrecta;
    public GameObject piezaIntrusa;
    public RotarPiezaFantasma piezaFantasmaB;
    bool victoriaPuzzleDeslizante = false;
    public GameObject imagenPuzzleCompleto;
    public GameObject pantallaVictoria;


    void Awake() //Guardar las posiciones originales/correctas de las piezas antes de que se mezclen las piezas del tablero
    {
        posicionCorrecta = new Vector3[piezas.Length];

        for (int i = 0; i < piezas.Length; i++)
        {
            posicionCorrecta[i] = piezas[i].position;
        }
    }

    void Update()
    {
        if (victoriaPuzzleDeslizante)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                VolverRecreativa();
            }

            return;
        }

        if (Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.G))
        {
            Ganar();
        }
        else
        {
            ComprobarVictoria();
        }
    }

    //Metodo que permite comprobar que las piezas estan colocadas en la posicion correcta, que las piezas del fantasma se vuelven originales ya que se han colocado correctamente entre ellas
    //y que la pieza intrusa ha desaparecido
    void ComprobarVictoria()
    {
        //Suponemos que las piezas estan correctamente colocadas, es decir, estan en su posicion original
        bool piezasBienColocadas = true;

        for (int i = 0; i < piezas.Length; i++) //con el bucle se va recorriendo cada una de ellas para ver en al posicion que se encuentran
        {
            if (Vector3.Distance(piezas[i].position, posicionCorrecta[i]) > 0.01f) //si la ldistancia actual de la pieza es mayor de 0.01f respecto su posicion original, 
                                                                                   //entonces no esta bien colocada
            {
                piezasBienColocadas = false; //por lo que el puzzle no esta completado
            }
        }

        if (piezasBienColocadas == true && piezaIntrusa.activeSelf == false &&
    piezaFantasmaB.fantasmaCorrecto == true && victoriaPuzzleDeslizante == false)
        {
            Ganar();
        }
    }

    void Ganar()
    {
        if (victoriaPuzzleDeslizante) return;

        victoriaPuzzleDeslizante = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegistrarMinijuegoCompletado("PuzzlePiezasDeslizante");
        }

        for (int i = 0; i < piezas.Length; i++)
        {
            MoverPieza movimiento = piezas[i].GetComponent<MoverPieza>();

            if (movimiento != null)
            {
                movimiento.enabled = false;
            }
        }

        piezaFantasmaB.enabled = false;

        imagenPuzzleCompleto.SetActive(true);
        pantallaVictoria.SetActive(true);

        Debug.Log("¡Puzzle Completado!");
    }

    void VolverRecreativa() //cuando el puzzle se ha completado correctamente y han pasado los 5s el jugador vuelve a la escena de la recreativa (por programar)
    {
        Debug.Log("Volviendo a la Recreativa");
        SceneManager.LoadScene("SCN_S00");
    }
}
