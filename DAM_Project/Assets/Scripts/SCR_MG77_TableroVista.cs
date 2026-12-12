using UnityEngine;

public class SCR_MG77_Celda : MonoBehaviour
{
    //Script en cada celda que detecta si está ocupada por una pieza o no
    public bool ocupada = false;

    public void OcuparCelda(bool estado) //La acción de colocar una pieza llama a este método
    {
        ocupada = estado;
    
    }
}

   
