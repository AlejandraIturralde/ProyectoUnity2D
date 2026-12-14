namespace AlejandraNivel1
{
using UnityEngine;

// Mueve al personaje con física interpolada y un pequeño margen para aceptar saltos.
[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 7f;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public AudioSource audioSource;
    public AudioClip jumpSound;
    [SerializeField, Min(1)] private float aceleracion = 60f;
    [SerializeField, Min(1)] private float frenado = 80f;
    [SerializeField, Range(0f, 0.2f)] private float margenSalto = 0.1f;
    [SerializeField, Range(0f, 0.2f)] private float anticipacionSalto = 0.12f;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float moveInput;
    private float ultimoSuelo = float.NegativeInfinity;
    private float ultimaPulsacion = float.NegativeInfinity;
    private bool saltoConsumido;
    private readonly ContactPoint2D[] contactos = new ContactPoint2D[16];
    private PhysicsMaterial2D materialMovimiento;
    private PlataformaMovil plataformaActual;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
        rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        // Evita quedarse pegado a los lados de las plataformas.
        materialMovimiento = new PhysicsMaterial2D("Movimiento sin friccion") { friction = 0f, bounciness = 0f };
        rb.sharedMaterial = materialMovimiento;
    }
    void Update()
    {
        if (Time.timeScale == 0) { moveInput = 0; ultimaPulsacion = float.NegativeInfinity; return; }
        moveInput = Input.GetAxisRaw("Horizontal");
        if (moveInput != 0) spriteRenderer.flipX = moveInput < 0;
        if (Input.GetButtonDown("Jump")) ultimaPulsacion = Time.time;
    }
    bool EstaEnSuelo()
    {
        plataformaActual = null;
        if (rb.linearVelocity.y > 0.1f) return false;
        int cantidad = rb.GetContacts(contactos);
        for (int i = 0; i < cantidad; i++)
        {
            var contacto = contactos[i];
            int capas = (1 << contacto.collider.gameObject.layer) | (1 << contacto.otherCollider.gameObject.layer);
            if (contacto.normal.y > 0.65f && (groundLayer.value & capas) != 0)
            {
                plataformaActual = contacto.collider.GetComponent<PlataformaMovil>();
                if (plataformaActual == null) plataformaActual = contacto.otherCollider.GetComponent<PlataformaMovil>();
                return true;
            }
        }
        return false;
    }
    void FixedUpdate()
    {
        bool enSuelo = EstaEnSuelo();
        if (enSuelo) { ultimoSuelo = Time.time; saltoConsumido = false; }
        float cambio = (Mathf.Abs(moveInput) > 0.01f ? aceleracion : frenado) * Time.fixedDeltaTime;
        float arrastre = plataformaActual != null ? plataformaActual.Velocidad.x : 0f;
        float horizontal = Mathf.MoveTowards(rb.linearVelocity.x - arrastre, moveInput * speed, cambio) + arrastre;
        rb.linearVelocity = new Vector2(horizontal, rb.linearVelocity.y);
        if (!saltoConsumido && Time.time - ultimaPulsacion <= anticipacionSalto && Time.time - ultimoSuelo <= margenSalto)
        {
            rb.linearVelocity = new Vector2(horizontal, jumpForce);
            ultimaPulsacion = float.NegativeInfinity;
            ultimoSuelo = float.NegativeInfinity;
            saltoConsumido = true;
            enSuelo = false;
            if (jumpSound != null) audioSource.PlayOneShot(jumpSound);
        }
        animator.SetBool("isJumping", !enSuelo);
        animator.SetBool("isMoving", Mathf.Abs(horizontal) > 0.1f);
    }
    void OnDisable() { ultimaPulsacion = float.NegativeInfinity; moveInput = 0; }
    void OnDestroy() { if (materialMovimiento != null) Destroy(materialMovimiento); }
}



}
