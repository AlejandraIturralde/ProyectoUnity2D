using UnityEngine;

// Camara horizontal comun: admite limites del mapa o limites del centro de la vista. Autor: Alejandra Iturralde
[RequireComponent(typeof(Camera))]
public class CamaraSeguimiento : MonoBehaviour
{
    [SerializeField] private Transform objetivo;
    [SerializeField, Min(0.1f)] private float suavizado = 6f;
    [SerializeField] private float limiteIzquierdo = 0f;
    [SerializeField] private float limiteDerecho = 100f;
    [SerializeField] private bool limitesDelMapa = false;
    [SerializeField] private float anticipacion = 0f;
    private float velocidad;
    private Camera camara;
    public float Suavizado { get => suavizado; set => suavizado = Mathf.Max(0.1f, value); }
    void Awake() { camara = GetComponent<Camera>(); }
    void Start()
    {
        if (objetivo != null) return;
        var jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null) objetivo = jugador.transform;
    }
    void LateUpdate()
    {
        if (objetivo == null) return;
        float margen = limitesDelMapa ? camara.orthographicSize * camara.aspect : 0f;
        float minimo = limiteIzquierdo + margen;
        float maximo = limiteDerecho - margen;
        float destino = minimo <= maximo ? Mathf.Clamp(objetivo.position.x + anticipacion, minimo, maximo) : (limiteIzquierdo + limiteDerecho) * 0.5f;
        float x;
        if (Mathf.Abs(destino - transform.position.x) > 15f) { x = destino; velocidad = 0; }
        else x = Mathf.SmoothDamp(transform.position.x, destino, ref velocidad, 1f / Mathf.Max(0.1f, suavizado));
        if (minimo <= maximo) x = Mathf.Clamp(x, minimo, maximo);
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
}
