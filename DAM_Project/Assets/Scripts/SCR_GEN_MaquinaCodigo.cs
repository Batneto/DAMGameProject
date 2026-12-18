using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class SCR_GEN_MaquinaCodigo : MonoBehaviour
{
    [SerializeField] private string codigoCorrecto = "1034";
    [SerializeField] private Vector2 posicion; //X negativo = izquierda, Y positivo = arriba

    private Transform teclado;
    private Text pantalla;
    private Text mensaje;
    private string introducido = "";

    private void Start()
    {
        //Contenedor que agrupa todo el teclado para poder moverlo
        GameObject contenedor = new GameObject("Teclado", typeof(RectTransform));
        contenedor.transform.SetParent(transform, false);
        contenedor.GetComponent<RectTransform>().anchoredPosition = posicion;
        teclado = contenedor.transform;

        //Pantalla y mensaje
        pantalla = CrearTexto("Pantalla", teclado, new Vector2(0, 350), 80, Color.black);
        mensaje = CrearTexto("Mensaje", teclado, new Vector2(0, 270), 35, Color.red);

        //Botones del 1 al 9
        for (int i = 0; i < 9; i++)
        {
            string numero = (i + 1).ToString();
            CrearBoton(numero, new Vector2(-140 + (i % 3) * 140, 130 - (i / 3) * 130), () => Pulsar(numero));
        }

        //Última fila: 0 y entrar
        CrearBoton("0", new Vector2(0, -260), () => Pulsar("0"));
        CrearBoton("OK", new Vector2(140, -260), Entrar);
    }

    private void OnEnable()
    {
        if (pantalla != null)
        {
            Borrar();
        }
    }

    private void Pulsar(string numero)
    {
        if (introducido.Length < codigoCorrecto.Length)
        {
            introducido += numero;
            pantalla.text = introducido;
            mensaje.text = "";
        }
    }

    private void Borrar()
    {
        introducido = "";
        pantalla.text = "";
        mensaje.text = "";
    }

    private void Entrar()
    {
        if (introducido != codigoCorrecto)
        {
            Borrar();
            mensaje.text = "Código incorrecto";
            return;
        }

        if (SCR_GEN_Inventario.Instance != null &&
            SCR_GEN_Inventario.Instance.ObtenerObjetos().Contains("mascara"))
        {
            SceneManager.LoadScene("SCN_SFIN");
        }
        else
        {
            Borrar();
            mensaje.text = "Te falta la máscara";
        }
    }

    //Crea un texto en pantalla
    private Text CrearTexto(string nombre, Transform padre, Vector2 posicion, int tamano, Color color)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(Text));
        objeto.transform.SetParent(padre, false);
        objeto.GetComponent<RectTransform>().anchoredPosition = posicion;
        objeto.GetComponent<RectTransform>().sizeDelta = new Vector2(600, 100);

        Text texto = objeto.GetComponent<Text>();
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.fontSize = tamano;
        texto.color = color;
        texto.alignment = TextAnchor.MiddleCenter;
        texto.raycastTarget = false;
        return texto;
    }

    //Crea un botón con su texto
    private void CrearBoton(string nombre, Vector2 posicion, UnityAction accion)
    {
        GameObject objeto = new GameObject("Btn_" + nombre, typeof(RectTransform), typeof(Image), typeof(Button));
        objeto.transform.SetParent(teclado, false);
        objeto.GetComponent<RectTransform>().anchoredPosition = posicion;
        objeto.GetComponent<RectTransform>().sizeDelta = new Vector2(110, 110);
        objeto.GetComponent<Image>().color = new Color(0.85f, 0.49f, 1f);
        objeto.GetComponent<Button>().onClick.AddListener(accion);

        Text texto = CrearTexto("Texto", objeto.transform, Vector2.zero, 45, Color.black);
        texto.text = nombre;
    }
}
