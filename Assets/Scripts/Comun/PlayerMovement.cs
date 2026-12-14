using UnityEngine;

// Movimiento comun: cada personaje conserva su velocidad, salto y parametro de animacion. Autor: Alejandra Iturralde
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Min(0)] public float velocidad = 6f;
    [Min(0)] public float jumpforce = 4f;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public AudioSource audioSource;
    public AudioClip jumpSound;
    [SerializeField] private string parametroMovimiento = "isRunning";
    [SerializeField] private bool girarEscala = true;
    [SerializeField] private bool suavizarMovimiento = false;
    [SerializeField] private bool sinFriccion = false;
    [SerializeField, Min(1)] private float aceleracion = 60f;
    [SerializeField, Min(1)] private float frenado = 80f;
    [SerializeField, Range(0, 0.2f)] private float margenSalto = 0.1f;
    [SerializeField, Range(0.03f, 0.2f)] private float anticipacionSalto = 0.12f;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer imagen;
    private Vector3 escalaInicial;
    private float entrada;
    private float ultimoSuelo = float.NegativeInfinity;
    private float ultimaPulsacion = float.NegativeInfinity;
    private bool saltoConsumido;
    private readonly ContactPoint2D[] contactos = new ContactPoint2D[16];
    private PhysicsMaterial2D materialMovimiento;
    private AlejandraNivel1.PlataformaMovil plataforma;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        imagen = GetComponentInChildren<SpriteRenderer>();
        escalaInicial = transform.localScale;
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        if (sinFriccion)
        {
            materialMovimiento = new PhysicsMaterial2D("Jugador sin friccion") { friction = 0, bounciness = 0 };
            rb.sharedMaterial = materialMovimiento;
        }
    }
    void Update()
    {
        if (Time.timeScale == 0) { entrada = 0; ultimaPulsacion = float.NegativeInfinity; return; }
        entrada = Input.GetAxisRaw("Horizontal");
        if (entrada != 0)
        {
            if (girarEscala)
                transform.localScale = new Vector3(Mathf.Abs(escalaInicial.x) * Mathf.Sign(entrada), escalaInicial.y, escalaInicial.z);
            else if (imagen != null) imagen.flipX = entrada < 0;
        }
        if (Input.GetButtonDown("Jump")) ultimaPulsacion = Time.time;
    }
    bool EstaEnSuelo()
    {
        plataforma = null;
        if (rb.linearVelocity.y > 0.1f) return false;
        int cantidad = rb.GetContacts(contactos);
        for (int i = 0; i < cantidad; i++)
        {
            var contacto = contactos[i];
            int capas = (1 << contacto.collider.gameObject.layer) | (1 << contacto.otherCollider.gameObject.layer);
            if (contacto.normal.y <= 0.65f || (groundLayer.value & capas) == 0) continue;
            plataforma = contacto.collider.GetComponent<AlejandraNivel1.PlataformaMovil>();
            if (plataforma == null) plataforma = contacto.otherCollider.GetComponent<AlejandraNivel1.PlataformaMovil>();
            return true;
        }
        return false;
    }
    void FixedUpdate()
    {
        bool enSuelo = EstaEnSuelo();
        if (enSuelo) { ultimoSuelo = Time.time; saltoConsumido = false; }
        float arrastre = plataforma != null ? plataforma.Velocidad.x : 0;
        float horizontal = entrada * velocidad + arrastre;
        if (suavizarMovimiento)
        {
            float cambio = (Mathf.Abs(entrada) > 0.01f ? aceleracion : frenado) * Time.fixedDeltaTime;
            horizontal = Mathf.MoveTowards(rb.linearVelocity.x - arrastre, entrada * velocidad, cambio) + arrastre;
        }
        rb.linearVelocity = new Vector2(horizontal, rb.linearVelocity.y);
        if (!saltoConsumido && Time.time - ultimaPulsacion <= anticipacionSalto && Time.time - ultimoSuelo <= margenSalto)
        {
            rb.linearVelocity = new Vector2(horizontal, jumpforce);
            ultimaPulsacion = ultimoSuelo = float.NegativeInfinity;
            saltoConsumido = true;
            enSuelo = false;
            if (jumpSound != null && audioSource != null) audioSource.PlayOneShot(jumpSound);
        }
        if (animator != null)
        {
            animator.SetBool("isJumping", !enSuelo);
            if (!string.IsNullOrEmpty(parametroMovimiento)) animator.SetBool(parametroMovimiento, Mathf.Abs(entrada) > 0.01f);
        }
    }
    void OnDisable() { entrada = 0; ultimaPulsacion = float.NegativeInfinity; }
    void OnDestroy() { if (materialMovimiento != null) Destroy(materialMovimiento); }
}
