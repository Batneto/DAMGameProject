using UnityEngine;
using UnityEngine.SceneManagement;

public class SCR_GEN_AbrirMinijuego : MonoBehaviour
{
    [SerializeField] private string minijuego;
    [SerializeField] private GameObject pantallaOscura;


    private void OnEnable()
    {
        if (GameManager.Instance != null && pantallaOscura != null)
        {
            pantallaOscura.SetActive(
                GameManager.Instance.MinijuegoCompletado(minijuego)
            );
        }
    }

    public void clickStart ()
    {
        if (string.IsNullOrEmpty(minijuego))
        {

            Debug.LogError("No se ha asignado la siguiente escena.");
        }

        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.MinijuegoCompletado(minijuego))
            {
                if (pantallaOscura != null)
                {
                    pantallaOscura.SetActive(true);

                    Debug.Log("El minijuego ya está completado");

                    return;
                }
            }
        }

        SceneManager.LoadScene(minijuego);

    }

}
