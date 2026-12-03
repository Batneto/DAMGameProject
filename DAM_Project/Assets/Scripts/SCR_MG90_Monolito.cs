using UnityEngine;

public class SCR_MG90_Monolito : MonoBehaviour
{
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
                estadoMonolito0 = false;
            }
            else
            {
                sr.sprite = sprite0; //lo apaga
                estadoMonolito0 = true;
            }
        }
    }
}
