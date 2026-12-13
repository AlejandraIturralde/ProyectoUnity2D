using UnityEngine;

// Camara que sigue al jugador en horizontal sin salirse de los bordes del nivel. Autor: Grupo
public class CamaraSeguimiento : MonoBehaviour
{
    [SerializeField] private Transform objetivo;
    [SerializeField] private float suavizado = 6f;
    [SerializeField] private float limiteIzquierdo = 0f;
    [SerializeField] private float limiteDerecho = 100f;

    public float Suavizado
    {
        get { return suavizado; }
        set { suavizado = Mathf.Max(0.1f, value); }
    }

    void Start()
    {
        if (objetivo == null)
        {
            GameObject jugador = GameObject.FindGameObjectWithTag("Player");
            if (jugador != null)
                objetivo = jugador.transform;
        }
    }

    // LateUpdate: se mueve despues de que el jugador ya se movio en ese frame
    void LateUpdate()
    {
        if (objetivo == null) return;

        float x = Mathf.Clamp(objetivo.position.x, limiteIzquierdo, limiteDerecho);
        Vector3 destino = new Vector3(x, transform.position.y, transform.position.z);

        // Si el jugador reaparecio lejos, la camara salta de una vez
        if (Mathf.Abs(destino.x - transform.position.x) > 15f)
            transform.position = destino;
        else
            transform.position = Vector3.Lerp(transform.position, destino, suavizado * Time.deltaTime);
    }
}
