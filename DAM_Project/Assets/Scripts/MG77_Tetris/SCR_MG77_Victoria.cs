using UnityEngine;
using UnityEngine.SceneManagement;

public class SCR_MG77_Victoria : MonoBehaviour
{
    public GameObject pantallaVictoria;
    public string sigEscena;
    bool pantallaActiva = false;

    public void MostrarPantalla()
    {
        pantallaVictoria.SetActive(true);
        pantallaActiva = true;

    }

void Update () 
    {
        if (pantallaActiva && Input.GetKeyDown(KeyCode.Return))
        {
            if (!string.IsNullOrEmpty(sigEscena))
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegistrarMinijuegoCompletado("PuzzlePiezasDeslizante");
            }
             
            SceneManager.LoadScene(sigEscena);
        }
    }
}
