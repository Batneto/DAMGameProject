using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class PacmanJuego : MonoBehaviour
{
    public Color[] colores;              // color de cada quesito: rojo, morado, verde
    public Sprite[] spritesRojo;         // los 6 sprites de cada fantasma (pares 0/1, 2/3, 4/5 = cola movida)
    public Sprite[] spritesMorado;
    public Sprite[] spritesVerde;
    public PacmanJugador jugador;
    public PacmanFantasma[] fantasmas;   
    public PacmanFantasma impostor;
    public PacmanCelda[] celdas;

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

    int capturados;

    void Start()
    {
        Time.timeScale = 0;              
        panelInicio.SetActive(true);
        panelFinal.SetActive(false);
        botonStart.onClick.AddListener(Empezar);
        botonOtraVez.onClick.AddListener(Volver);
        PintarVidas();                   // NUEVO
    }

    void Update()
    {
        if (ganado)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                Volver();
            }

            return;
        }

        // Empezar el minijuego pulsando espacio
        if (panelInicio.activeSelf && Input.GetKeyDown(KeyCode.Space))
        {
            Empezar();
        }

        // Atajo de pruebas
        if (Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.G))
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

    // devuelve el sprite (frame 0..5) del fantasma del color indicado
    public Sprite DameSprite(int color, int frame)
    {
        if (color == 0) return spritesRojo[frame];
        if (color == 1) return spritesMorado[frame];
        return spritesVerde[frame];
    }

    
    void PintarVidas()
    {
        if (textoVidas != null) textoVidas.text = "VIDAS: " + vidas;
    }

    
    public void Capturado(int color)
    {
        quesitos[capturados].color = colores[color];
        capturados++;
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
        if (ganado) return;

        ganado = true;
        panelInicio.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegistrarMinijuegoCompletado("MG80");
        }

        if (recompensa != null)
        {
            recompensa.EntregarRecompensa();
        }

        panelFinal.SetActive(true);
        Time.timeScale = 0;
    }

    // vuelve a la sala de los 80
    public void Volver()
    {
        Time.timeScale = 1;
        if (Application.CanStreamedLevelBeLoaded(escenaVuelta))
        {
            SceneManager.LoadScene(escenaVuelta);
        }
        else
        {
            Debug.Log("No existe la escena " + escenaVuelta + ", se reinicia el minijuego.");
            Reiniciar();
        }
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}