using UnityEngine;

// Clase base de los enemigos de la Escena 2: elige el estado y cada hijo define cómo se comporta. Autor: Marcos López
public abstract class Enemigo : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 2f;
    [SerializeField] private bool spriteMiraALaIzquierda = false;

    [Header("Deteccion del jugador")]
    [SerializeField] private float rangoVision = 6f;
    [SerializeField] private float rangoAtaque = 3f;

    [Header("Al ser pisado")]
    [SerializeField] private int puntosAlPisar = 100;

    protected Transform jugador;
    protected Rigidbody2D rb;
    protected bool derrotado = false;

    private EstadoEnemigo estadoActual = EstadoEnemigo.Patrullar;

    // ---------- PROPIEDADES ----------

    public float Velocidad
    {
        get { return velocidad; }
        set { velocidad = Mathf.Max(0f, value); }          // no puede ser negativa
    }

    public float RangoVision
    {
        get { return rangoVision; }
        set { rangoVision = Mathf.Max(0f, value); }
    }

    public float RangoAtaque
    {
        get { return rangoAtaque; }
        set { rangoAtaque = Mathf.Clamp(value, 0f, rangoVision); }   // nunca mayor que la vision
    }

    public int PuntosAlPisar
    {
        get { return puntosAlPisar; }
        set { puntosAlPisar = Mathf.Max(0, value); }
    }

    // Cualquiera puede leer el estado, pero solo esta clase lo cambia
    public EstadoEnemigo EstadoActual
    {
        get { return estadoActual; }
        private set { estadoActual = value; }
    }

    // ---------- CICLO DE UNITY ----------

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Pasa los valores del Inspector por las propiedades para validarlos
        Velocidad = velocidad;
        RangoVision = rangoVision;
        RangoAtaque = rangoAtaque;
        PuntosAlPisar = puntosAlPisar;
    }

    protected virtual void Start()
    {
        GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");
        if (objetoJugador != null)
            jugador = objetoJugador.transform;
    }

    protected virtual void Update()
    {
        if (jugador == null || derrotado) return;

        EstadoActual = DecidirEstado();

        // Maquina de estados: segun el estado, se ejecuta un comportamiento
        switch (EstadoActual)
        {
            case EstadoEnemigo.Patrullar:
                Patrullar();
                break;
            case EstadoEnemigo.Perseguir:
                Perseguir();
                break;
            case EstadoEnemigo.Atacar:
                Atacar();
                break;
        }
    }

    // ---------- ESTADOS ----------

    // Elige el estado segun que tan cerca esta el jugador
    protected virtual EstadoEnemigo DecidirEstado()
    {
        float distancia = Vector2.Distance(transform.position, jugador.position);

        if (distancia <= rangoAtaque)
            return EstadoEnemigo.Atacar;
        if (distancia <= rangoVision)
            return EstadoEnemigo.Perseguir;
        return EstadoEnemigo.Patrullar;
    }

    // Cada tipo de enemigo hace estas tres cosas a su manera
    protected abstract void Patrullar();
    protected abstract void Perseguir();
    protected abstract void Atacar();

    // ---------- PISOTON ----------

    // La llama el jugador cuando cae encima del enemigo
    public void RecibirPisoton()
    {
        if (derrotado) return;
        derrotado = true;

        GameManager.Instance.AddScore(puntosAlPisar);
        AlSerDerrotado();
    }

    // Por defecto desaparece; cada hijo puede hacerlo a su manera
    protected virtual void AlSerDerrotado()
    {
        Destroy(gameObject);
    }

    // ---------- AYUDAS PARA LOS HIJOS ----------

    // Camina en horizontal hacia una posicion X
    protected void MoverHacia(float x, float rapidez)
    {
        if (rb == null) return;

        float distanciaX = x - transform.position.x;

        if (Mathf.Abs(distanciaX) < 0.1f)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);   // ya llego
            return;
        }

        float direccion = Mathf.Sign(distanciaX);
        rb.linearVelocity = new Vector2(direccion * rapidez, rb.linearVelocity.y);
        MirarHacia(x);
    }

    // Voltea el sprite para que mire hacia una posicion X
    protected void MirarHacia(float x)
    {
        bool mirarDerecha = x > transform.position.x;
        if (spriteMiraALaIzquierda)
            mirarDerecha = !mirarDerecha;

        // Solo cambia el signo de X, asi respeta el tamaño que tenga el enemigo
        Vector3 escala = transform.localScale;
        escala.x = Mathf.Abs(escala.x) * (mirarDerecha ? 1f : -1f);
        transform.localScale = escala;
    }

    // Dibuja los rangos en la vista Scene para ajustarlos facil
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoVision);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoAtaque);
    }
}
