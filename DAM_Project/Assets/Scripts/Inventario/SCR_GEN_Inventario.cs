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

    [SerializeField] private Image imagenObjeto1;
    [SerializeField] private List<ObjetoVisual> imagenesObjetos;

    private List<string> objetos = new List<string>();

   private void Awake()
{
    if (Instance == null)
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);

        imagenObjeto1.gameObject.SetActive(false);
    }
    else
    {
        Destroy(gameObject);
    }
}
    public void AñadirObjeto(string idObjeto, Sprite imagen)
    {
        if (objetos.Contains(idObjeto))
        {
            Debug.Log("Ya tienes este objeto.");
            return;
        }

        objetos.Add(idObjeto);

            Debug.Log("Imagen del inventario: " + imagenObjeto1);
            Debug.Log("Sprite recibido: " + imagen);

            imagenObjeto1.sprite = imagen;
            imagenObjeto1.gameObject.SetActive(true);

        Debug.Log("Objeto añadido al inventario: " + idObjeto);
    }
    public List<string> ObtenerObjetos()
{
    return new List<string>(objetos);
}

public void CargarObjetos(List<string> objetosGuardados)
{
    objetos.Clear();

    imagenObjeto1.gameObject.SetActive(false);

    if (objetosGuardados == null)
    {
        return;
    }

    foreach (string id in objetosGuardados)
    {
        objetos.Add(id);

        foreach (ObjetoVisual objeto in imagenesObjetos)
        {
            if (objeto.idObjeto == id)
            {
                imagenObjeto1.sprite = objeto.imagen;
                imagenObjeto1.gameObject.SetActive(true);
                break;
            }
        }
    }
}   


}