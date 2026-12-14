namespace AlejandraNivel1
{
using UnityEngine;
// Recoleccion de la escena 1 mediante la interfaz compartida del grupo.
public class Collectible : MonoBehaviour, global::IRecolectable
{
    public int points = 10;
    public AudioClip collectSound;
    private bool collected;
    void OnTriggerEnter2D(Collider2D other) { if (other.CompareTag("Player")) Recolectar(); }
    public void Recolectar()
    {
        if (collected || GameManager.Instance == null || GameManager.Instance.JuegoTerminado) return;
        collected = true;
        GameManager.Instance.RegistrarRecoleccion(points);
        if (collectSound != null && Camera.main != null) AudioSource.PlayClipAtPoint(collectSound, Camera.main.transform.position);
        Destroy(gameObject);
    }
}

}
