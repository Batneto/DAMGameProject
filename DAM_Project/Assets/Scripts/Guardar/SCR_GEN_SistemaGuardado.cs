
using System.IO;
using UnityEngine;

public static class SCR_GEN_SistemaGuardado
{
    private static string ObtenerRuta(int ranura)
    {
        return Path.Combine(
            Application.persistentDataPath,
            "Partida" + ranura + ".json"
        );
    }

    public static void Guardar(int ranura, DatosPartida datos)
    {
        string json = JsonUtility.ToJson(datos, true);

        File.WriteAllText(ObtenerRuta(ranura), json);

        Debug.Log("Partida guardada en ranura " + ranura);
    }

    public static DatosPartida Cargar(int ranura)
    {
        string ruta = ObtenerRuta(ranura);

        if (!File.Exists(ruta))
        {
            Debug.Log("No existe partida en la ranura " + ranura);
            return null;
        }

        string json = File.ReadAllText(ruta);

        return JsonUtility.FromJson<DatosPartida>(json);
    }
}
