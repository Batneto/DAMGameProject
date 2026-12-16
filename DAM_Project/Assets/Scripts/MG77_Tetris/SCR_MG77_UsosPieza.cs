using UnityEngine;
using UnityEngine.UI;

public class SCR_MG77_UsosPieza : MonoBehaviour
{

    public int usosRestantes;
    public SCR_MG77_Tablero tablero;
    public string nombrePieza;

    public void clickPieza()
    {
        tablero.SeleccionarPieza(nombrePieza,this);
    }
    public void restarUso()
    {
        usosRestantes--;
        if (usosRestantes <= 0)
        {
            GetComponent<Button>().interactable = false;
        }
        
    }

}
