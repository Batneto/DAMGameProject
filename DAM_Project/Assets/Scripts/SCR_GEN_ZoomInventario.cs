using UnityEngine;

public class SCR_GEN_ZoomInventario : MonoBehaviour
{
    private void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OcultarInventarioPorZoom(true);
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OcultarInventarioPorZoom(false);
        }
    }
}