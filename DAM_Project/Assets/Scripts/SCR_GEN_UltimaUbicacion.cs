using UnityEngine;

//Este script permite crear un asset que almacena el plano que se estaba mostrando antes de cambiar de escena/sala

[CreateAssetMenu(fileName = "PlanoAnterior", menuName = "Almacenar plano anterior")]
public class SCR_GEN_UltimaUbicacion :ScriptableObject
{
    private int planoAnterior;

    public int PlanoAnterior
    {
        get => planoAnterior;
        set => planoAnterior = value;

    }
}


