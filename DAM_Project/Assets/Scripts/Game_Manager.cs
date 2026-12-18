using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject canvasPausa;
    public GameObject canvasInventario;

    [Header("Botones del menú de pausa")]
    public Button botonSalirMinijuego;
    public Button botonVolverMenu;

    // Cada minijuego y la sala a la que se vuelve al salir de él
    private static readonly Dictionary<string, string> salaDeMinijuego = new Dictionary<string, string>
    {
        { "SCN_MG77", "SCN_SWC" },
        { "SCN_MG80", "SCN_S80" },
        { "SCN_MG90", "SCN_S90" },
        { "PuzzlePiezasDeslizante", "SCN_S00" }
    };

    private bool EsMinijuego(string nombreEscena)
    {
        return salaDeMinijuego.ContainsKey(nombreEscena);
    }

    private bool estaPausado = false;

    private bool inventarioOcultoPorZoom = false;

    private bool vitrinaAbierta = false;

    private bool oficinaAbierta = false;

    private List<string> minijuegosCompletados = new List<string>();
    private List<string> recompensasRecogidas = new List<string>();

    private void Awake()
    {
        Debug.Log("GAME MANAGER: Awake ejecutado");

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            Debug.Log("GAME MANAGER: Persistente creado");

            canvasPausa.SetActive(false);

            BuscarBotonesPausa();
        }
        else
        {
            Destroy(gameObject);
            Debug.Log("GAME MANAGER: Duplicado eliminado");
        }
    }

    private void Start()
            {
                SceneManager.sceneLoaded += AlCargarEscena;
                AlCargarEscena(SceneManager.GetActiveScene(), LoadSceneMode.Single);
            }

            private void OnDestroy()
            {
                SceneManager.sceneLoaded -= AlCargarEscena;
            }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        ControlarInventario(escena, modo);
        ActualizarBotonesPausa();
    }

    private void ControlarInventario(Scene escena, LoadSceneMode modo)
    {
        if (canvasInventario != null)
        {
            canvasInventario.SetActive(
                escena.name != "SCN_Menu" &&
                escena.name != "SCN_SFIN" &&
                !EsMinijuego(escena.name) &&
                !estaPausado &&
                !inventarioOcultoPorZoom
            );
        }
    }

    public void OcultarInventarioPorZoom(bool ocultar)
    {
        inventarioOcultoPorZoom = ocultar;

        ControlarInventario(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            AlternarPausa();
        }
    }

    public void AlternarPausa()
    {
        estaPausado = !estaPausado;

        canvasPausa.SetActive(estaPausado);

        Time.timeScale = estaPausado ? 0 : 1;

        ActualizarBotonesPausa();
        ControlarInventario(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    // Muestra "Salir del minijuego" solo dentro de un minijuego
    // y "Volver al menú principal" solo en las salas del juego.
    private void ActualizarBotonesPausa()
    {
        BuscarBotonesPausa();

        string escena = SceneManager.GetActiveScene().name;
        bool enMinijuego = EsMinijuego(escena);

        if (botonSalirMinijuego != null)
            botonSalirMinijuego.gameObject.SetActive(enMinijuego);

        if (botonVolverMenu != null)
            botonVolverMenu.gameObject.SetActive(!enMinijuego && escena != "SCN_Menu");

        Debug.Log("GAME MANAGER: escena " + escena + " | minijuego = " + enMinijuego);
    }

    // Si los campos del Inspector están vacíos, busca los botones por nombre dentro del canvas de pausa
    private void BuscarBotonesPausa()
    {
        if (canvasPausa == null) return;

        foreach (Button b in canvasPausa.GetComponentsInChildren<Button>(true))
        {
            if (botonSalirMinijuego == null && b.name == "Btn_SalirMinijuego") botonSalirMinijuego = b;
            if (botonVolverMenu == null && b.name == "Btn_VolverMenu") botonVolverMenu = b;
        }

        if (botonSalirMinijuego == null)
            Debug.LogWarning("GAME MANAGER: falta asignar botonSalirMinijuego");
        if (botonVolverMenu == null)
            Debug.LogWarning("GAME MANAGER: falta asignar botonVolverMenu");
    }

    private void ReanudarJuego()
    {
        estaPausado = false;
        canvasPausa.SetActive(false);
        Time.timeScale = 1;
    }

    // Sale del minijuego sin ganarlo: no se registra como completado.
    public void SalirDelMinijuego()
    {
        string escena = SceneManager.GetActiveScene().name;

        if (!salaDeMinijuego.TryGetValue(escena, out string sala))
        {
            return;
        }

        ReanudarJuego();
        SceneManager.LoadScene(sala);
    }

    // Vuelve al menú principal. Se destruye este GameManager (y el inventario que
    // cuelga de él) para que el de SCN_Menu se cree de nuevo y sus botones sigan
    // funcionando. Lo que no se haya guardado se pierde.
    public void VolverAlMenuPrincipal()
    {
        ReanudarJuego();

        SCR_GEN_Inventario.Instance = null;
        Instance = null;
        Destroy(gameObject);

        SceneManager.LoadScene("SCN_Menu");
    }

    public void RegistrarMinijuegoCompletado(string idMinijuego)
    {
        if (!minijuegosCompletados.Contains(idMinijuego))
        {
            minijuegosCompletados.Add(idMinijuego);

            Debug.Log("Minijuego completado: " + idMinijuego);
        }
    }

    public bool MinijuegoCompletado(string idMinijuego)
    {
        return minijuegosCompletados.Contains(idMinijuego);
    }

    public void RegistrarRecompensaRecogida(string idRecompensa)
    {
        if (!recompensasRecogidas.Contains(idRecompensa))
        {
            recompensasRecogidas.Add(idRecompensa);
            Debug.Log("Recompensa recogida: " + idRecompensa);
        }
    }

    public bool RecompensaRecogida(string idRecompensa)
    {
        return recompensasRecogidas.Contains(idRecompensa);
    }

    public void RegistrarVitrinaAbierta()
    {
        vitrinaAbierta = true;
        Debug.Log("Vitrina abierta.");
    }

    public bool VitrinaAbierta()
    {
        return vitrinaAbierta;
    }

    public void RegistrarOficinaAbierta()
    {
        oficinaAbierta = true;
        Debug.Log("Oficina abierta.");
    }

    public bool OficinaAbierta()
    {
        return oficinaAbierta;
    }

    public void GuardarPartida()
    {
        SCR_GEN_CambiarEscena navegador =
            FindFirstObjectByType<SCR_GEN_CambiarEscena>();

        if (navegador == null)
        {
            Debug.LogError("No se ha encontrado SCR_GEN_CambiarEscena.");
            return;
        }

        SCR_GEN_Inventario inventario = SCR_GEN_Inventario.Instance;

        if (inventario == null)
        {
            Debug.LogError("La instancia del inventario es NULL.");
            return;
        }

        DatosPartida datos = new DatosPartida();

        datos.escena = SceneManager.GetActiveScene().name;
        datos.indiceCamara = navegador.IndiceActual;
        datos.vitrinaAbierta = vitrinaAbierta;
        datos.oficinaAbierta = oficinaAbierta;
        datos.objetos = inventario.ObtenerObjetos();
        datos.minijuegosCompletados = new List<string>(minijuegosCompletados);
        datos.recompensasRecogidas = new List<string>(recompensasRecogidas);

        Debug.Log("Objetos guardados: " + datos.objetos.Count);

        foreach (string objeto in datos.objetos)
        {
            Debug.Log("Objeto guardado: " + objeto);
        }

        SCR_GEN_SistemaGuardado.Guardar(1, datos);
    }

    public void ContinuarPartida()
    {
        DatosPartida datos = SCR_GEN_SistemaGuardado.Cargar(1);

        if (datos == null)
        {
            Debug.Log("No hay ninguna partida guardada.");
            return;
        }

        Time.timeScale = 1;

        StartCoroutine(CargarPartida(datos));
    }

    private IEnumerator CargarPartida(DatosPartida datos)
    {
        
        vitrinaAbierta = datos.vitrinaAbierta;
        oficinaAbierta = datos.oficinaAbierta;


        minijuegosCompletados = datos.minijuegosCompletados ?? new List<string>();
        recompensasRecogidas = datos.recompensasRecogidas ?? new List<string>();

        Debug.Log("Minijuegos recuperados: " + minijuegosCompletados.Count);
        Debug.Log("Recompensas recuperadas: " + recompensasRecogidas.Count);
        
        SceneManager.LoadScene(datos.escena);

        yield return null;

        SCR_GEN_CambiarEscena navegador =
            FindFirstObjectByType<SCR_GEN_CambiarEscena>();

        if (navegador != null)
        {
            navegador.CargarPerspectiva(datos.indiceCamara);
        }
        else
        {
            Debug.LogError("No se ha encontrado SCR_GEN_CambiarEscena.");
        }

        SCR_GEN_Inventario inventario =
            FindFirstObjectByType<SCR_GEN_Inventario>();

        if (inventario != null)
        {
            inventario.CargarObjetos(datos.objetos);
        }
    }

    public void NuevaPartida()
    {
        Time.timeScale = 1;

        vitrinaAbierta = false;
        oficinaAbierta = false;

        minijuegosCompletados.Clear();
        recompensasRecogidas.Clear();

        Debug.Log("Minijuegos completados: " + minijuegosCompletados.Count);
        Debug.Log("Recompensas recogidas: " + recompensasRecogidas.Count);

        if (SCR_GEN_Inventario.Instance != null)
        {
            SCR_GEN_Inventario.Instance.CargarObjetos(
                new System.Collections.Generic.List<string>()
            );
        }

        SceneManager.LoadScene("SCN_SWC");
    }
}