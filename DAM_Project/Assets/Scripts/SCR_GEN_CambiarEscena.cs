using UnityEngine;
using UnityEngine.UI;

public class SCR_GEN_CambiarEscena : MonoBehaviour
{

    [SerializeField] private SCR_GEN_UltimaUbicacion guardarPlano;

    private int numPlanos => contenedorFondo.childCount;
    [SerializeField] private int[] planoEnfrente;

    [SerializeField] private RectTransform contenedorFondo;
  

    private int indiceActual = 0;
    public int IndiceActual => indiceActual;

    void Start()
    {
        if (guardarPlano == null)
        {
            Debug.LogError("No se ha asigando el asset PlanoAnterior");
            return;
        }

        int planoAnterior = guardarPlano.PlanoAnterior; //Lee el id del plano que se ha guardado
        
        Debug.Log("CambiarPared arrancado, numPlanos = " + numPlanos);
        
        if (numPlanos > 0)
        {
            
            if (planoAnterior >= 0)
            {
                indiceActual = planoEnfrente[planoAnterior];
                Debug.Log("Plano anterior = " + planoAnterior);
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
            Debug.LogError("No hay puntos de cámara asignados");
        }

        guardarPlano.PlanoAnterior = -1;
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

    public void CargarPerspectiva(int indice)
{
    if (indice < 0 || indice >= numPlanos)
    {
        Debug.LogError("El índice de cámara guardado no es válido.");
        return;
    }

    indiceActual = indice;
    MoverCamaraAPared(indiceActual);

    Debug.Log("Perspectiva recuperada: " + indiceActual);
}

    private void MoverCamaraAPared(int indice)
    {
        Debug.Log("MoverCamaraAPared llamado con indice = " + indice);

        RectTransform fondo = (RectTransform)contenedorFondo.GetChild(indice);

        Vector2 nuevaPos = new Vector2(-fondo.anchoredPosition.x, contenedorFondo.anchoredPosition.y);
        contenedorFondo.anchoredPosition = nuevaPos;
       
    }
}
