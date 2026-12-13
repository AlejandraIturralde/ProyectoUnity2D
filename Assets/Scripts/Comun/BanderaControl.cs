using UnityEngine;

// Bandera a mitad del recorrido de la Escena 2: al tocarla, el jugador reaparece aqui en vez de al inicio. Autor: Marcos López
public class BanderaControl : MonoBehaviour
{
    [SerializeField] private Color colorApagada = new Color(0.5f, 0.5f, 0.5f);
    [SerializeField] private int puntos = 20;
    [SerializeField] private AudioClip sonidoActivar;

    private bool activada = false;

    public bool Activada
    {
        get { return activada; }
    }

    void Start()
    {
        GetComponent<SpriteRenderer>().color = colorApagada;
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (activada || !otro.CompareTag("Player")) return;
        activada = true;

        PlayerCollision jugador = otro.GetComponent<PlayerCollision>();
        if (jugador != null)
            jugador.CambiarPuntoDeReaparicion(new Vector3(transform.position.x, transform.position.y + 0.5f, 0f));

        GetComponent<SpriteRenderer>().color = Color.white;   // se "enciende"
        GameManager.Instance.AddScore(puntos);

        if (sonidoActivar != null)
            AudioSource.PlayClipAtPoint(sonidoActivar, Camera.main.transform.position);
    }
}
