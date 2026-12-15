using UnityEngine;

public class SCR_MG90_Porton : MonoBehaviour
{
    [SerializeField] private string letra;
    private bool roto = false;

    public void Romper()
    {
        if (roto) return;
        roto = true;

        SCR_MG90_GameManager.Instance.ActivarPalanca(letra);
        gameObject.SetActive(false);
        SCR_MG90_AudioManager.Instance.ReproducirRomperPorton();
    }
}
