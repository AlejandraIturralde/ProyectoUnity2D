using System.Collections;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public AudioClip hurtSound;          // sonido al perder UNA vida
    public AudioClip crashSound;         // sonido al perder TODAS (Game Over)
    public float fallLimit = -10f;       // si cae por debajo de esta Y, pierde vida
    public float invincibleTime = 1.5f;  // segundos que parpadea sin recibir dano
    public float fuerzaRebote = 8f;      // salto que da al pisar un enemigo

    private Vector3 startPosition;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool invincible = false;
    private bool isDead = false;

    void Start()
    {
        startPosition = transform.position;   // guarda donde empieza
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (transform.position.y < fallLimit)
            Hit(true);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Si cae encima de un enemigo (la normal del choque apunta hacia arriba), lo pisa y rebota
        Enemigo enemigo = collision.gameObject.GetComponent<Enemigo>();
        if (enemigo != null && collision.GetContact(0).normal.y > 0.5f)
        {
            enemigo.RecibirPisoton();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaRebote);
            return;
        }

        if (collision.gameObject.CompareTag("Obstaculo"))
            Hit(false);
    }

    // La bandera de control cambia el lugar donde reaparece el jugador
    public void CambiarPuntoDeReaparicion(Vector3 nuevoPunto)
    {
        startPosition = nuevoPunto;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstaculo"))
            Hit(false);

        // Cualquier objeto que se pueda recoger (moneda, llave...) se recoge igual
        IRecolectable recolectable = other.GetComponent<IRecolectable>();
        if (recolectable != null)
            recolectable.Recolectar();
    }

    void Hit(bool fell)
    {
        if (isDead) return;
        if (invincible && !fell) return;

        bool sigueVivo = GameManager.Instance.LoseLife();

        if (sigueVivo)
        {
            PlaySound(hurtSound != null ? hurtSound : crashSound);
            Respawn();
        }
        else
        {
            isDead = true;
            PlaySound(crashSound);
        }
    }

    void Respawn()
    {
        transform.position = startPosition;
        rb.linearVelocity = Vector2.zero;
        StartCoroutine(Parpadear());
    }

    IEnumerator Parpadear()
    {
        invincible = true;
        float t = 0f;
        while (t < invincibleTime)
        {
            if (sr != null) sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.1f);
            t += 0.1f;
        }
        if (sr != null) sr.enabled = true;
        invincible = false;
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null)
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
    }
}