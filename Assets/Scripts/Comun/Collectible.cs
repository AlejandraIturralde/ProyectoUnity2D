using UnityEngine;

// Recolectable comun: entrega puntos o recupera vidas y registra el objeto en el inventario. Autor: Alejandra Iturralde
public class Collectible : MonoBehaviour, IRecolectable
{
    public int points = 10;
    [SerializeField, Min(0)] private int vidasRecuperadas = 0;
    public AudioClip collectSound;
    public bool cuentaParaGanar = true;   // false = solo da puntos, no hace falta recogerla para pasar de nivel
    public string nombreObjeto = "Moneda"; // nombre con el que se guarda en el inventario (Moneda, Gema...)

    [SerializeField] private bool objetivoEscena1 = false;
    private bool collected = false;

    void Start()
    {
        // Le avisa al GameManager que existe una moneda mas
        if (cuentaParaGanar && !objetivoEscena1 && vidasRecuperadas == 0)
            GameManager.Instance.RegisterCoin();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) Recolectar();
    }

    // La llama el jugador al tocarla (interfaz IRecolectable)
    public void Recolectar()
    {
        if (collected || GameManager.Instance == null || GameManager.Instance.JuegoTerminado) return;
        var gestor = GameManager.Instance;
        if (gestor.EnTransicion) return;
        // Con las vidas completas se conserva la gema para poder usarla despues.
        if (vidasRecuperadas > 0 && !gestor.CambiarVida(vidasRecuperadas)) return;
        collected = true;

        if (vidasRecuperadas > 0)
            gestor.AgregarObjeto(nombreObjeto);
        else if (objetivoEscena1)
            GameManager.Instance.RegistrarRecoleccion(points);
        else
        {
            GameManager.Instance.AddScore(points);
            GameManager.Instance.AgregarObjeto(nombreObjeto);
        }

        if (collectSound != null)
            AudioSource.PlayClipAtPoint(collectSound, Camera.main.transform.position);

        // Avisa que la recogieron (si era la ultima, pasa al siguiente nivel)
        if (cuentaParaGanar && !objetivoEscena1)
            GameManager.Instance.CoinCollected();

        Destroy(gameObject);
    }
}

