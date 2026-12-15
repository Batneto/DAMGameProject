using UnityEngine;

public class SCR_MG90_Monolito : MonoBehaviour
{

    [Header("Piedra afectada")]
    [SerializeField] private SCR_MG90_Piedra piedra;

    [Header("Direcciones")]
    [SerializeField] private Vector2 direccionAbajo = Vector2.down;
    [SerializeField] private Vector2 direccionArriba = Vector2.up;

    [Header("Sprites")]
    [SerializeField] private Sprite sprite0; //sprite monolito apagado
    [SerializeField] private Sprite sprite1; //sprite monolito activado

    private SpriteRenderer sr;
    private bool estadoMonolito0 = true;   //el monolito está apagado?

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = sprite0;     //asigna a sr el sprite inicial
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            if(estadoMonolito0)
            {
                sr.sprite = sprite1;  //lo activa
                SCR_MG90_AudioManager.Instance.ReproducirMonolito();
                //SCR_MG90_AudioManager.Instance.ReproducirAguaFadeIn(); 
                estadoMonolito0 = false;
                piedra.CambiarSentido(direccionAbajo);  //mueve la piedra abajo
            }
            else
            {
                sr.sprite = sprite0; //lo apaga
                SCR_MG90_AudioManager.Instance.ReproducirMonolito(); 
                //SCR_MG90_AudioManager.Instance.ReproducirAguaFadeIn();
                estadoMonolito0 = true;
                piedra.CambiarSentido(direccionArriba);  //mueve la piedra arriba
            }
        }
    }
}
