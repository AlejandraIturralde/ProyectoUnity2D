using UnityEngine;
using UnityEngine.SceneManagement;

// Puerta de salida de la Escena 2: si ya esta abierta, guarda el avance y carga la siguiente escena. Autor: Marcos López
public class Puerta : MonoBehaviour
{
    [SerializeField] private string siguienteEscena = "EscenaFinal";
    [SerializeField] private Sprite spriteAbierta;
    [SerializeField] private AudioClip sonidoAbrir;

    private bool abierta = false;

    // Se puede leer desde afuera, pero solo se abre con el metodo Abrir()
    public bool Abierta
    {
        get { return abierta; }
    }

    public string SiguienteEscena
    {
        get { return siguienteEscena; }
        set
        {
            if (!string.IsNullOrEmpty(value))   // no acepta un nombre vacio
                siguienteEscena = value;
        }
    }

    // La llama la Llave cuando el jugador la recoge
    public void Abrir()
    {
        if (abierta) return;
        abierta = true;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && spriteAbierta != null)
            sr.sprite = spriteAbierta;

        if (sonidoAbrir != null)
            AudioSource.PlayClipAtPoint(sonidoAbrir, Camera.main.transform.position);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (!abierta || !otro.CompareTag("Player")) return;

        // Guarda con el gestor comun (puntaje, vidas, tiempo e inventario) y pasa a la siguiente escena
        GameManager.Instance.GuardarPartida(siguienteEscena);
        SceneManager.LoadScene(siguienteEscena);
    }
}
