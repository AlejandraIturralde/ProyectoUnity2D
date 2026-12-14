using System.Collections;
using UnityEngine;

// Dano comun: ambos jugadores usan las mismas vidas y parpadeo, con reglas configurables por nivel. Autor: Alejandra Iturralde
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerCollision : MonoBehaviour, AlejandraNivel1.IDanable
{
    public AudioClip hurtSound;
    public AudioClip crashSound;
    public float fallLimit = -10f;
    [Min(0.1f)] public float invincibleTime = 1.5f;
    public float fuerzaRebote = 8f;
    [SerializeField] private bool reaparecerTrasGolpe = true;
    [SerializeField] private bool derrotaAlCaer = false;
    [SerializeField] private bool obstaculoMortal = false;
    [SerializeField] private bool permitirPisoton = true;
    private Vector3 startPosition;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool invincible;
    private bool isDead;
    private Coroutine parpadeo;
    public int VidaActual => GameManager.Instance != null ? GameManager.Instance.Vidas : 0;
    void Awake()
    {
        startPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }
    void Update()
    {
        if (isDead || transform.position.y >= fallLimit || GameManager.Instance == null || GameManager.Instance.JuegoTerminado) return;
        if (derrotaAlCaer) Morir();
        else AplicarDano(1, true);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        var enemigo = collision.gameObject.GetComponent<Enemigo>();
        if (permitirPisoton && enemigo != null && collision.contactCount > 0 && collision.GetContact(0).normal.y > 0.5f)
        {
            enemigo.RecibirPisoton();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaRebote);
            return;
        }
        if (obstaculoMortal && collision.gameObject.CompareTag("Obstacle")) Morir();
        else if (collision.gameObject.CompareTag("Obstaculo")) AplicarDano(1, false);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstaculo")) AplicarDano(1, false);
        var recolectable = other.GetComponent<IRecolectable>();
        if (recolectable != null) recolectable.Recolectar();
    }
    public void CambiarPuntoDeReaparicion(Vector3 nuevoPunto) { startPosition = nuevoPunto; }
    public bool RecibirDano(int cantidad) { return AplicarDano(Mathf.Abs(cantidad), false); }
    public bool CambiarVida(int cantidad)
    {
        if (cantidad < 0) return RecibirDano(-cantidad);
        return GameManager.Instance != null && GameManager.Instance.CambiarVida(cantidad, invincibleTime);
    }
    bool AplicarDano(int cantidad, bool caida)
    {
        var gestor = GameManager.Instance;
        if (isDead || gestor == null || gestor.JuegoTerminado || cantidad <= 0 || (invincible && !caida)) return false;
        int antes = gestor.Vidas;
        if (caida) gestor.LoseLife();
        else gestor.CambiarVida(-cantidad, invincibleTime);
        if (gestor.Vidas == antes) return false;
        if (gestor.Vidas <= 0)
        {
            isDead = true;
            PlaySound(crashSound);
            return true;
        }
        PlaySound(hurtSound != null ? hurtSound : crashSound);
        if (reaparecerTrasGolpe) { transform.position = startPosition; rb.linearVelocity = Vector2.zero; }
        if (parpadeo != null) StopCoroutine(parpadeo);
        parpadeo = StartCoroutine(Parpadear());
        return true;
    }
    void Morir()
    {
        if (isDead || GameManager.Instance == null || GameManager.Instance.JuegoTerminado) return;
        isDead = true;
        PlaySound(crashSound);
        GameManager.Instance.GameOver();
    }
    IEnumerator Parpadear()
    {
        invincible = true;
        float tiempo = 0;
        while (tiempo < invincibleTime)
        {
            if (sr != null) sr.enabled = !sr.enabled;
            yield return new WaitForSecondsRealtime(0.1f);
            tiempo += 0.1f;
        }
        if (sr != null) sr.enabled = true;
        invincible = false;
        parpadeo = null;
    }
    void PlaySound(AudioClip clip)
    {
        if (clip != null) AudioSource.PlayClipAtPoint(clip, Camera.main != null ? Camera.main.transform.position : transform.position);
    }
    void OnDisable()
    {
        if (parpadeo != null) StopCoroutine(parpadeo);
        parpadeo = null;
        invincible = false;
        if (sr != null) sr.enabled = true;
    }
}
