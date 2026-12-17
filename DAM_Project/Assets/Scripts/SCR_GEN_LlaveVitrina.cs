using UnityEngine;

public class SCR_GEN_LlaveVitrina : MonoBehaviour
{
    [SerializeField] private Sprite imagenLlave;

    public void clickLlave()
    {
        if (SCR_GEN_Inventario.Instance != null && GameManager.Instance != null)
        {
            if (!GameManager.Instance.RecompensaRecogida("llaveVitrina"))
            {
                SCR_GEN_Inventario.Instance.AñadirObjeto("llaveVitrina", imagenLlave);

                if (SCR_GEN_Inventario.Instance.ObtenerObjetos().Contains("llaveVitrina"))
                {
                    GameManager.Instance.RegistrarRecompensaRecogida("llaveVitrina");

                    Debug.Log("Llave de la vitrina recogida.");
                }
            }
        }
    }
}
