using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SCR_GEN_Inventario : MonoBehaviour
{
    [System.Serializable]
    public class ObjetoVisual
    {
        public string idObjeto;
        public Sprite imagen;
    }
    public static SCR_GEN_Inventario Instance;

    [SerializeField] private Image[] imagenesHuecos;
    [SerializeField] private List<ObjetoVisual> imagenesObjetos;

    private List<string> objetos = new List<string>() { "", "", "", "" };
    private int objetoSeleccionado = -1;

private void Awake()
{
    Debug.Log("INVENTARIO: Awake ejecutado");

    if (Instance == null)
    {
        Instance = this;

        for (int i = 0; i < imagenesHuecos.Length; i++)
            {
                imagenesHuecos[i].gameObject.SetActive(false);
            }
    }
    else
    {
        Destroy(gameObject);
    }
}
    public void AñadirObjeto(string idObjeto, Sprite imagen)
    {
        if (string.IsNullOrEmpty(idObjeto) || imagen == null)
        {
            return;
        }

        if (objetos.Contains(idObjeto))
        {
            Debug.Log("Ya tienes este objeto.");
            return;
        }

        for (int i = 0; i < objetos.Count; i++)
        {
            if (objetos[i] == "")
            {
                objetos[i] = idObjeto;

                imagenesHuecos[i].sprite = imagen;
                imagenesHuecos[i].gameObject.SetActive(true);

                Debug.Log("Objeto añadido al inventario: " + idObjeto);
                return;
            }
        }
    }

    public void deseleccionar()
    {
        if (objetoSeleccionado != -1)
        {
            imagenesHuecos[objetoSeleccionado].transform.localScale = Vector3.one;
            objetoSeleccionado = -1;
        }
    }

    public void seleccionarObjeto(int posicion)
    {

        if (posicion < 0 || posicion >= objetos.Count)
        {
            return;
        }

        if (objetos[posicion] == "")
        {
            return;
        }

        if (objetoSeleccionado == posicion)
        {
            deseleccionar();
        }
        else
        {
            deseleccionar();
            objetoSeleccionado = posicion;
            imagenesHuecos[posicion].transform.localScale = new Vector3(1.50f, 1.50f, 1f);
        }
    }

    public void retirarObjeto(int posicion)
    {
        if (posicion < 0 || posicion >= objetos.Count)
        {
            return;
        }

        if (objetos[posicion] == "")
        {
            return;
        }

        if (objetoSeleccionado == posicion)
        {
            deseleccionar();
        }

        Debug.Log("Objeto retirado del inventario: " + objetos[posicion]);

        objetos[posicion] = "";

        imagenesHuecos[posicion].sprite = null;
        imagenesHuecos[posicion].gameObject.SetActive(false);
    }

    public void usarObjetoSeleccionado()
    {
        if (objetoSeleccionado != -1)
        {
            retirarObjeto(objetoSeleccionado);
        }
    }

    public string obtenerObjetoSeleccionado()
    {
        if (objetoSeleccionado != -1)
        {
            return objetos[objetoSeleccionado];
        }

        return "";
    }

    public List<string> ObtenerObjetos()
{
    return new List<string>(objetos);
}


    public void CargarObjetos(List<string> objetosGuardados)
    {
        Debug.Log("INVENTARIO: Iniciando recuperación.");
        deseleccionar();

        for (int i = 0; i < objetos.Count; i++)
        {
            objetos[i] = "";
            imagenesHuecos[i].gameObject.SetActive(false);
        }

        if (objetosGuardados == null)
        {
            Debug.LogError("INVENTARIO: La lista guardada es NULL.");
            return;
        }

        for (int i = 0; i < objetosGuardados.Count && i < objetos.Count; i++)
        {
            string id = objetosGuardados[i];

            if (string.IsNullOrEmpty(id))
            {
                continue;
            }

            bool encontrado = false;

            foreach (ObjetoVisual objeto in imagenesObjetos)
            {
                if (objeto.idObjeto == id)
                {
                    objetos[i] = id;

                    imagenesHuecos[i].sprite = objeto.imagen;
                    imagenesHuecos[i].gameObject.SetActive(true);

                    Debug.Log("INVENTARIO: Imagen recuperada correctamente: " + id);
                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                Debug.LogError("INVENTARIO: No se encontró la imagen para: " + id);
            }
        }
    }


}