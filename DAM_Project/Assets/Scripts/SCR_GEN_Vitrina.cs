using UnityEngine;

public class SCR_GEN_Vitrina : MonoBehaviour
{

    [SerializeField] private GameObject mascara;
    [SerializeField] private Sprite imagenMascara;
    

    private void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            mascara.SetActive(GameManager.Instance.VitrinaAbierta() &&
                !GameManager.Instance.RecompensaRecogida("mascara"));
        }
    }

    public void clickVitrina()
    {
        if (SCR_GEN_Inventario.Instance != null && GameManager.Instance != null)
        {
            if (GameManager.Instance.VitrinaAbierta())
            {
                return;
            }

            if (SCR_GEN_Inventario.Instance.obtenerObjetoSeleccionado() == "llaveVitrina")
            {
                Debug.Log("Llave de la vitrina correcta.");

                SCR_GEN_Inventario.Instance.usarObjetoSeleccionado();
                GameManager.Instance.RegistrarVitrinaAbierta();

                mascara.SetActive(true);
            }
            else
            {
                Debug.Log("Necesitas la llave de la vitrina.");
            }
        }

    }

    public void clickMascara()
    {
        if (SCR_GEN_Inventario.Instance != null && GameManager.Instance != null)
        {
            if (GameManager.Instance.VitrinaAbierta() &&
                !GameManager.Instance.RecompensaRecogida("mascara"))
            {
                SCR_GEN_Inventario.Instance.AñadirObjeto("mascara", imagenMascara);

                if (SCR_GEN_Inventario.Instance.ObtenerObjetos().Contains("mascara"))
                {
                    GameManager.Instance.RegistrarRecompensaRecogida("mascara");

                    mascara.SetActive(false);
                }
            }
        }
    }
}