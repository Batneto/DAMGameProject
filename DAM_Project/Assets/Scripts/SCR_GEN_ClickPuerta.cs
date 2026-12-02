using UnityEngine;
using UnityEngine.SceneManagement;

public class SCR_GEN_ClickPuerta : MonoBehaviour
{
    [SerializeField] private string sigEscena;

    [SerializeField] private SCR_GEN_UltimaUbicacion guardarPlano; //Aquí se vincula el asset en el que se guardará el plano activo antes de cambiar de sala

    [SerializeField] private bool guardar;
    [SerializeField] private int idPlano;

    public void clickPuerta ()
    {
        if (string.IsNullOrEmpty(sigEscena))
        {

            Debug.LogError("No se ha asignado la siguiente escena.");
        }

       
        if (guardar==true)
        {
            //Se guarda el plano desde el que cambiamos de sala si hemos elegido que sí en el inspector
            guardarPlano.PlanoAnterior = idPlano;
        }
        
        //Carga la siguiente escena
        SceneManager.LoadScene(sigEscena);

    }

}
