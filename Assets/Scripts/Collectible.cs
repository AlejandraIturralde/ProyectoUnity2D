using UnityEngine;

// Moneda: suma puntos, se guarda en el inventario y (si cuenta para ganar) avisa al GameManager. Autor: Grupo
public class Collectible : MonoBehaviour, IRecolectable
{
    public int points = 10;
    public AudioClip collectSound;
    public bool cuentaParaGanar = true;   // false = solo da puntos, no hace falta recogerla para pasar de nivel
    public string nombreObjeto = "Moneda"; // nombre con el que se guarda en el inventario (Moneda, Gema...)

    private bool collected = false;

    void Start()
    {
        // Le avisa al GameManager que existe una moneda mas
        if (cuentaParaGanar)
            GameManager.Instance.RegisterCoin();
    }

    // La llama el jugador al tocarla (interfaz IRecolectable)
    public void Recolectar()
    {
        if (collected) return;
        collected = true;

        GameManager.Instance.AddScore(points);
        GameManager.Instance.AgregarObjeto(nombreObjeto);

        if (collectSound != null)
            AudioSource.PlayClipAtPoint(collectSound, Camera.main.transform.position);

        // Avisa que la recogieron (si era la ultima, pasa al siguiente nivel)
        if (cuentaParaGanar)
            GameManager.Instance.CoinCollected();

        Destroy(gameObject);
    }
}
