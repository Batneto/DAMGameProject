using UnityEngine;

public class SCR_MG90_GameManager : MonoBehaviour
{
    public static SCR_MG90_GameManager Instance;

    [SerializeField] private GameObject RioA_0;  //default
    [SerializeField] private GameObject RioA_1;  //palanca activada
    [SerializeField] private GameObject RioB_0;
    [SerializeField] private GameObject RioB_1;
    [SerializeField] private GameObject RioCompleto;   //con los trozos que no estan en los segmentos
    [SerializeField] private GameObject PanelVictoria;

    private bool palancaA_estado0 = true;
    private bool palancaB_estado0 = true;
    private bool ganado = false;

    private void Awake()
    {
        Instance = this;
    }

    public void ActivarPalanca(string letra)
    {
        switch(letra)
        {
            case"A":
                if(palancaA_estado0)
                {
                    RioA_0.SetActive(false);
                    RioA_1.SetActive(true);
                }
                else
                {
                    RioA_0.SetActive(true);
                    RioA_1.SetActive(false);
                }
                palancaA_estado0 = !palancaA_estado0;
                break;
            
            case"B":
                if(palancaB_estado0)
                {
                    RioB_0.SetActive(false);
                    RioB_1.SetActive(true);
                }       
                else
                {
                    RioB_0.SetActive(true);
                    RioB_1.SetActive(false);
                }
                palancaB_estado0 = !palancaB_estado0;
                break;

            case "C":
                Ganar();
                break;
        }
    }

    public void Ganar()
    {
        if (ganado) return;

        ganado = true;

        RioCompleto.SetActive(false);
        RioA_0.SetActive(false);
        RioA_1.SetActive(false);
        RioB_0.SetActive(false);
        RioB_1.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegistrarMinijuegoCompletado("MG90");
        }

        PanelVictoria.SetActive(true);
        Time.timeScale = 0f;
    }

    private void Update()
    {
        if (ganado)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                CambiarEscena();
            }
            return;
        }

        // Atajo de pruebas
        if (Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.G))
        {
            Ganar();
            return;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void CambiarEscena()
    {
        Time.timeScale = 1f;

        UnityEngine.SceneManagement.SceneManager.LoadScene("SCN_S90");
    }

}
