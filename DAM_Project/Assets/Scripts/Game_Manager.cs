
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject canvasPausa;
    public GameObject canvasInventario;

    private bool estaPausado = false;

    private void Awake()
    {
        Debug.Log("GAME MANAGER: Awake ejecutado");

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            Debug.Log("GAME MANAGER: Persistente creado");

            canvasPausa.SetActive(false);
        }
        else
        {
            Destroy(gameObject);
            Debug.Log("GAME MANAGER: Duplicado eliminado");
        }
    }

    private void Start()
            {
                SceneManager.sceneLoaded += ControlarInventario;
                ControlarInventario(SceneManager.GetActiveScene(), LoadSceneMode.Single);
            }

            private void OnDestroy()
            {
                SceneManager.sceneLoaded -= ControlarInventario;
            }

    private void ControlarInventario(Scene escena, LoadSceneMode modo)
    {
        if (canvasInventario != null)
        {
            canvasInventario.SetActive(
                escena.name != "SCN_Menu" &&
                escena.name != "SCN_MG80" &&
                escena.name != "SCN_MG90" &&
                escena.name != "PuzzlePiezasDeslizante" &&
                !estaPausado
            );
        }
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

        ControlarInventario(SceneManager.GetActiveScene(), LoadSceneMode.Single);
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
        datos.objetos = inventario.ObtenerObjetos();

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

        if (SCR_GEN_Inventario.Instance != null)
        {
            SCR_GEN_Inventario.Instance.CargarObjetos(
                new System.Collections.Generic.List<string>()
            );
        }

        SceneManager.LoadScene("SCN_SHA");
    }
}
