using UnityEngine;

public class SCR_MG90_AudioManager : MonoBehaviour
{
    public static SCR_MG90_AudioManager Instance;

    [Header("Clips")]
    [SerializeField] private AudioClip sonidoPalanca;
    [SerializeField] private AudioClip sonidoMonolito;
    [SerializeField] private AudioClip sonidoRomperPorton;
    // Añade aquí los que vayas necesitando

    private AudioSource audioSource;

    private void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void ReproducirPalanca()
    {
        if (sonidoPalanca != null) audioSource.PlayOneShot(sonidoPalanca);
    }

    public void ReproducirMonolito()
    {
        if (sonidoMonolito != null) audioSource.PlayOneShot(sonidoMonolito);
    }

    public void ReproducirRomperPorton()
    {
        if (sonidoRomperPorton != null) audioSource.PlayOneShot(sonidoRomperPorton);
    }
}