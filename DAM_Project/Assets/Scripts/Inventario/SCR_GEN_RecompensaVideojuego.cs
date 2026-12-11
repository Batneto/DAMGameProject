using UnityEngine;

public class SCR_GEN_RecompensaVideojuego : MonoBehaviour
{
    [SerializeField] private string idObjeto;
    [SerializeField] private Sprite imagenObjeto;

    public void EntregarRecompensa()
    {
        if (SCR_GEN_Inventario.Instance == null)
        {
            Debug.LogError("No se ha encontrado el InventarioManager.");
            return;
        }

        SCR_GEN_Inventario.Instance.AñadirObjeto(idObjeto, imagenObjeto);
    }
}