using UnityEngine;

// Bala del EnemigoTirador: viaja en linea recta y desaparece al chocar o al pasar su tiempo de vida. Autor: Marcos López
public class Proyectil : MonoBehaviour
{
    [SerializeField] private float tiempoDeVida = 4f;

    private Rigidbody2D rb;

    public float TiempoDeVida
    {
        get { return tiempoDeVida; }
        set { tiempoDeVida = Mathf.Max(0.5f, value); }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Lo llama el EnemigoTirador justo despues de crear la bala
    public void Lanzar(Vector2 direccion, float rapidez)
    {
        rb.linearVelocity = direccion * rapidez;
        Destroy(gameObject, tiempoDeVida);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        // La bala tiene el tag "Obstaculo", asi que el PlayerCollision del jugador ya le quita la vida.
        // Aqui solo hay que borrar la bala cuando toca al jugador o al piso.
        if (otro.CompareTag("Player") || otro.gameObject.layer == LayerMask.NameToLayer("Ground"))
            Destroy(gameObject);
    }
}
