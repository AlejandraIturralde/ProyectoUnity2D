namespace AlejandraNivel1
{
using UnityEngine;

// Sigue al personaje horizontalmente sin mostrar el exterior del nivel.
[RequireComponent(typeof(Camera))]
public class SeguimientoCamara : MonoBehaviour
{
    [SerializeField] private Transform jugador;
    [SerializeField, Min(0.01f)] private float suavizado = 0.2f;
    [SerializeField] private float anticipacion = 1.5f;
    [SerializeField] private float bordeIzquierdo = -11f;
    [SerializeField] private float bordeDerecho = 50f;
    private float velocidad;
    private float altura;
    private Camera camara;
    void Awake() { camara = GetComponent<Camera>(); altura = transform.position.y; }
    void LateUpdate()
    {
        if (jugador == null) return;
        float mitad = camara.orthographicSize * camara.aspect;
        float minimo = bordeIzquierdo + mitad;
        float maximo = bordeDerecho - mitad;
        float destino = minimo <= maximo ? Mathf.Clamp(jugador.position.x + anticipacion, minimo, maximo) : (bordeIzquierdo + bordeDerecho) / 2f;
        float x = Mathf.SmoothDamp(transform.position.x, destino, ref velocidad, suavizado);
        if (minimo <= maximo) x = Mathf.Clamp(x, minimo, maximo);
        transform.position = new Vector3(x, altura, transform.position.z);
    }
}

}
