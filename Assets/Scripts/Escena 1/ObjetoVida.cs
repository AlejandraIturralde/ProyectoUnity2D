namespace AlejandraNivel1
{
using System.Collections.Generic;
using UnityEngine;

// Aplica curacion o dano al jugador al tocar el objeto. Autor: Alejandra Iturralde
[RequireComponent(typeof(Collider2D))]
public class ObjetoVida : MonoBehaviour
{
    [Tooltip("Positivo para curar; negativo para hacer daño.")]
    public int cambioVida = 1;
    public AudioClip sonidoVida;
    public bool desaparecerAlUsar = true;
    private bool usado;
    private Collider2D zona;
    private readonly List<Collider2D> contactos = new List<Collider2D>();
    private ContactFilter2D filtro;

    void Awake()
    {
        zona = GetComponent<Collider2D>();
        filtro = ContactFilter2D.noFilter;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        AplicarEfecto(other);
    }

    void FixedUpdate()
    {
        if (cambioVida >= 0 || usado || !zona.enabled || !zona.isTrigger) return;
        zona.Overlap(filtro, contactos);
        foreach (Collider2D contacto in contactos)
        {
            AplicarEfecto(contacto);
            if (usado) break;
        }
    }

    void AplicarEfecto(Collider2D other)
    {
        if (usado) return;

        global::PlayerCollision jugador = other.GetComponentInParent<global::PlayerCollision>();
        if (jugador == null || !jugador.CambiarVida(cambioVida)) return;
        if (sonidoVida != null)
        {
            AudioSource.PlayClipAtPoint(sonidoVida, transform.position);
        }

        if (desaparecerAlUsar)
        {
            usado = true;
            Destroy(gameObject);
        }
    }
}

}

