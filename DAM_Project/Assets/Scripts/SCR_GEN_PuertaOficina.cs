using UnityEngine;

public class SCR_GEN_PuertaOficina : MonoBehaviour
{
    [SerializeField] private SCR_GEN_ClickPuerta puerta;

    public void clickOficina()
    {
        if (SCR_GEN_Inventario.Instance != null && GameManager.Instance != null)
        {
            if (GameManager.Instance.OficinaAbierta())
            {
                puerta.clickPuerta();
                return;
            }

            if (SCR_GEN_Inventario.Instance.obtenerObjetoSeleccionado() == "llaves")
            {
                Debug.Log("Llave de la oficina correcta.");

                SCR_GEN_Inventario.Instance.usarObjetoSeleccionado();
                GameManager.Instance.RegistrarOficinaAbierta();

                puerta.clickPuerta();
            }
            else
            {
                Debug.Log("Necesitas la llave de la oficina.");
            }
        }
    }
}
