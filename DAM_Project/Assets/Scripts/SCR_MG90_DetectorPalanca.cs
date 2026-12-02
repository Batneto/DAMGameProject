using UnityEngine;

public class SCR_MG90_DetectorPalanca : MonoBehaviour
{
    //Escribes la letra que seria la palanca
    //Si abre y cierra el rioA, pues A
    [SerializeField] private string letra;  

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            SCR_MG90_GameManager.Instance.ActivarPalanca(letra);
        }
    }

}
