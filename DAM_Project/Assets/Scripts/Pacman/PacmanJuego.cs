using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class PacmanJuego : MonoBehaviour
{
    public Color[] colores;              // color de cada quesito: rojo, morado, verde
    public Sprite[] spritesFantasma;     // sprite de cada color: rojo, morado, verde              
    public PacmanJugador jugador;
    public PacmanFantasma[] fantasmas;   
    public PacmanFantasma impostor;
    public PacmanCelda[] celdas;

    public Text textoPuntos;
    public Text textoVidas;              
    public Image[] quesitos;             
    public GameObject panelInicio;
    public GameObject panelFinal;
    public Button botonStart;
    public Button botonOtraVez;

    public int vidas = 3;                
    public SCR_GEN_RecompensaVideojuego recompensa;   // la llave
    public string escenaVuelta = "SCN_S80";
    public bool ganado;

    int puntos;
    int capturados;

    void Start()
    {
        Time.timeScale = 0;              
        panelInicio.SetActive(true);
        panelFinal.SetActive(false);
        botonStart.onClick.AddListener(Empezar);
        botonOtraVez.onClick.AddListener(Volver);
        textoPuntos.text = "PUNTOS: 0";
        PintarVidas();                   // NUEVO
    }

    void Update()
    {
        // por si falla el boton: ESPACIO tambien empieza
        if (panelInicio.activeSelf && Input.GetKeyDown(KeyCode.Space))
        {
            Empezar();
        }

        
        if (Input.GetKeyDown(KeyCode.P) && !ganado)
        {
            Ganar();
        }
    }

    void OnDestroy()
    {
        Time.timeScale = 1;
    }

    public void Empezar()
    {
        panelInicio.SetActive(false);
        Time.timeScale = 1;
    }

    public void SumarPuntos(int cantidad)
    {
        puntos = puntos + cantidad;
        textoPuntos.text = "PUNTOS: " + puntos;
    }

    
    void PintarVidas()
    {
        if (textoVidas != null) textoVidas.text = "VIDAS: " + vidas;
    }

    
    public void Capturado(int color)
    {
        quesitos[capturados].color = colores[color];
        capturados++;
        SumarPuntos(500);
        if (capturados == fantasmas.Length)
        {
            impostor.Irse();
        }
    }

    
    public void Morir()
    {
        vidas--;                         
        PintarVidas();
        if (vidas <= 0)
        {
            Reiniciar();                 
            return;
        }

        
        jugador.Recolocar();
        for (int i = 0; i < fantasmas.Length; i++)
        {
            if (fantasmas[i].modo != PacmanFantasma.ENCERRADO) fantasmas[i].Recolocar();
        }
        impostor.Recolocar();
        for (int i = 0; i < celdas.Length; i++)
        {
            if (!celdas[i].capturada) celdas[i].Abrir();
        }
    }

    
    public void Ganar()
    {
        ganado = true;
        if (recompensa != null) recompensa.EntregarRecompensa();   // la llave va al inventario
        panelFinal.SetActive(true);
        Time.timeScale = 0;
    }

    // vuelve a la sala de los 80
    public void Volver()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(escenaVuelta);
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}