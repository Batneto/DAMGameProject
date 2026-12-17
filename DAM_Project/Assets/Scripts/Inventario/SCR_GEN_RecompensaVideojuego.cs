using UnityEngine;

public class SCR_GEN_RecompensaVideojuego : MonoBehaviour
{
    [SerializeField] private string idObjeto;
    [SerializeField] private Sprite imagenObjeto;

    public void EntregarRecompensa()
    {
        if (SCR_GEN_Inventario.Instance == null || GameManager.Instance == null)
        {
            Debug.LogError("No se ha encontrado el inventario o el GameManager.");
            return;
        }

        if (GameManager.Instance.RecompensaRecogida(idObjeto))
        {
            return;
        }

        SCR_GEN_Inventario.Instance.AñadirObjeto(idObjeto, imagenObjeto);

        if (SCR_GEN_Inventario.Instance.ObtenerObjetos().Contains(idObjeto))
        {
            GameManager.Instance.RegistrarRecompensaRecogida(idObjeto);
        }
    }
}