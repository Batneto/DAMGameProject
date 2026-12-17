using UnityEngine;

public class SCR_GEN_Gacha : MonoBehaviour
{
    [SerializeField] private Sprite imagenLlave;

    public void clickGacha()
    {
        if (SCR_GEN_Inventario.Instance != null && GameManager.Instance != null)
        {
            if (GameManager.Instance.RecompensaRecogida("llaves"))
            {
                return;
            }

            if (SCR_GEN_Inventario.Instance.obtenerObjetoSeleccionado() == "moneda")
            {
                Debug.Log("Moneda correcta.");

                SCR_GEN_Inventario.Instance.usarObjetoSeleccionado();
                SCR_GEN_Inventario.Instance.AñadirObjeto("llaves", imagenLlave);

                if (SCR_GEN_Inventario.Instance.ObtenerObjetos().Contains("llaves"))
                {
                    GameManager.Instance.RegistrarRecompensaRecogida("llaves");
                }
            }
            else
            {
                Debug.Log("Necesitas la moneda.");
            }
        }

    }
}
