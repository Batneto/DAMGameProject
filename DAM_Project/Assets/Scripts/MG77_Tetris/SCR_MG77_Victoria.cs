using UnityEngine;
using UnityEngine.SceneManagement;

public class SCR_MG77_Victoria : MonoBehaviour
{
    public GameObject pantallaFin;
    public string sigEscena;
    bool pantallaActiva = false;

    public void MostrarPantalla()
    {
        pantallaFin.SetActive(true);
        pantallaActiva = true;

    }

void Update () 
    {
        if (pantallaActiva && Input.GetKeyDown(KeyCode.Return))
        {
            if (!string.IsNullOrEmpty(sigEscena)) 
            SceneManager.LoadScene(sigEscena);
        }
    }
}
