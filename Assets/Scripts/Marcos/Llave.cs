using UnityEngine;

// Llave de la Escena 2: al recogerla suma puntos, entra al inventario y abre la puerta de salida. Autor: Marcos López
public class Llave : MonoBehaviour, IRecolectable
{
    [SerializeField] private Puerta puerta;
    [SerializeField] private int puntos = 50;
    [SerializeField] private AudioClip sonidoRecoger;

    private bool recogida = false;

    public int Puntos
    {
        get { return puntos; }
        set { puntos = Mathf.Max(0, value); }
    }

    // La llama el jugador al tocarla (interfaz IRecolectable)
    public void Recolectar()
    {
        if (recogida) return;
        recogida = true;

        // Puntaje e inventario son estado global: se cambian en el GameManager, no aqui
        GameManager.Instance.AddScore(puntos);
        GameManager.Instance.AgregarObjeto("Llave");

        if (sonidoRecoger != null)
            AudioSource.PlayClipAtPoint(sonidoRecoger, Camera.main.transform.position);

        if (puerta != null)
            puerta.Abrir();

        Destroy(gameObject);
    }
}
