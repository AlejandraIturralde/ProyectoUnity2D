namespace AlejandraNivel1
{
using UnityEngine;

// Desplaza una plataforma de nubes horizontalmente entre dos extremos. Autor: Alejandra Iturralde
[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(Rigidbody2D))]
public class PlataformaMovil : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float distancia = 0.65f;
    [SerializeField, Min(0.1f)] private float frecuencia = 0.8f;
    public Vector2 Velocidad { get; private set; }
    private Rigidbody2D cuerpo;
    private Vector2 origen;
    private float inicio;
    void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        cuerpo.bodyType = RigidbodyType2D.Kinematic;
        cuerpo.gravityScale = 0;
        cuerpo.interpolation = RigidbodyInterpolation2D.Interpolate;
        origen = cuerpo.position;
        inicio = Time.fixedTime;
    }
    void FixedUpdate()
    {
        Vector2 destino = origen + Vector2.right * (Mathf.Sin((Time.fixedTime - inicio) * frecuencia) * distancia);
        Velocidad = (destino - cuerpo.position) / Time.fixedDeltaTime;
        cuerpo.MovePosition(destino);
    }
}

}
