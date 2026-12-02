using UnityEngine;

public class SCR_MG90_GameManager : MonoBehaviour
{
    public static SCR_MG90_GameManager Instance;

    [SerializeField] private GameObject RioA_0;
    [SerializeField] private GameObject RioA_1;
    [SerializeField] private GameObject RioB_0;
    [SerializeField] private GameObject RioB_1;
    [SerializeField] private GameObject RioCompleto;

    private bool palancaA_estado = true;
    private bool palancaB_estado = true;

    private void Awake()
    {
        Instance = this;
    }

    public void ActivarPalanca(string letra)
    {
        switch(letra)
        {
            case"A":
                if(palancaA_estado)
                {
                    RioA_0.SetActive(false);
                    RioA_1.SetActive(true);
                }
                else
                {
                    RioA_0.SetActive(true);
                    RioA_1.SetActive(false);
                }
                palancaA_estado = !palancaA_estado;
                break;
            
            case"B":
                if(palancaB_estado)
                {
                    RioB_0.SetActive(false);
                    RioB_1.SetActive(true);
                }
                else
                {
                    RioB_0.SetActive(true);
                    RioB_1.SetActive(false);
                }
                palancaB_estado = !palancaB_estado;
                break;
            
        }
    }

}
