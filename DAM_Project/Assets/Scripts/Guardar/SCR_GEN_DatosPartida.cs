using System;
using System.Collections.Generic;

[Serializable]
public class DatosPartida
{
    public string escena;
    public int indiceCamara;
    public bool vitrinaAbierta = false;
    public bool oficinaAbierta = false;
    public List<string> objetos = new List<string>();
    public List<string> minijuegosCompletados = new List<string>();
    public List<string> recompensasRecogidas = new List<string>();
}