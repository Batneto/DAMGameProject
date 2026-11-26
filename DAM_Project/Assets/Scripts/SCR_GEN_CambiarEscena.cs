using UnityEngine;
using UnityEngine.UI;

public class SCR_GEN_CambiarEscena : MonoBehaviour
{

    [SerializeField] private SCR_GEN_UltimaUbicacion guardarPlano;

    private int numPlanos => contenedorFondo.childCount;
    [SerializeField] private int[] planoEnfrente;

    [SerializeField] private RectTransform contenedorFondo;
  

    private int indiceActual = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (guardarPlano == null)
        {
            Debug.LogError("No se ha asigando el asset PlanoAnterior");
            return;
        }

        int planoAnterior = guardarPlano.PlanoAnterior; //Lee el id del plano que se ha guardado
        guardarPlano.PlanoAnterior = -1;

        Debug.Log("CambiarPared arrancado, numPlanos = " + numPlanos + ", plano anterior = "+ planoAnterior);
        
        if (numPlanos > 0)
        {
            if (planoAnterior >= 0 && planoAnterior < planoEnfrente.Length)
            {
                indiceActual = planoEnfrente[planoAnterior];
                MoverCamaraAPared(indiceActual);
            }
            else
            {
                indiceActual = 0;
                MoverCamaraAPared(0);
            }
        }
        else
        {
            Debug.LogError("No hay puntos de cámara asignados en el Inspector/mete los gameObjects en Puntos Camara Pared");
        }
    }

    public void Derecha()
    {
        if(indiceActual==numPlanos-1){      
            indiceActual = 0;
            MoverCamaraAPared(0);
        } else {
            indiceActual++;
            MoverCamaraAPared(indiceActual);
        }

        Debug.Log("Indice: " + indiceActual);
    }

    public void Izquierda()
    {
        if(indiceActual==0){
            indiceActual = numPlanos-1;
            MoverCamaraAPared(numPlanos-1);
        } else {
            indiceActual--;
            MoverCamaraAPared(indiceActual);
        }

        Debug.Log("Click izquierda");

        Debug.Log("Indice: " + indiceActual);
    }

    private void MoverCamaraAPared(int indice)
    {
        Debug.Log("MoverCamaraAPared llamado con indice = " + indice);

        RectTransform fondo = (RectTransform)contenedorFondo.GetChild(indice);

        Vector2 nuevaPos = new Vector2(-fondo.anchoredPosition.x, contenedorFondo.anchoredPosition.y);
        contenedorFondo.anchoredPosition = nuevaPos;
       
    }
}
