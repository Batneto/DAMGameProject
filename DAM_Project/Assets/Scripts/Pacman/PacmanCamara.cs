using UnityEngine;

// Camara que sigue a Pacman (mas cerca) sin salirse del mapa.
public class PacmanCamara : MonoBehaviour
{
    public Transform objetivo;                              // Pacman
    public Vector2 minimo = new Vector2(-0.5f, -0.5f);      // esquina de abajo a la izquierda del mapa
    public Vector2 maximo = new Vector2(28.5f, 32.5f);      // esquina de arriba a la derecha del mapa

    Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        float medioAlto = cam.orthographicSize;
        float medioAncho = medioAlto * cam.aspect;

        float x = objetivo.position.x;
        float y = objetivo.position.y;

        // si el mapa cabe entero a lo ancho (o alto), se queda centrado en ese eje
        if (medioAncho * 2 >= maximo.x - minimo.x) x = (minimo.x + maximo.x) / 2;
        else x = Mathf.Clamp(x, minimo.x + medioAncho, maximo.x - medioAncho);

        if (medioAlto * 2 >= maximo.y - minimo.y) y = (minimo.y + maximo.y) / 2;
        else y = Mathf.Clamp(y, minimo.y + medioAlto, maximo.y - medioAlto);

        transform.position = new Vector3(x, y, -10);
    }
}
