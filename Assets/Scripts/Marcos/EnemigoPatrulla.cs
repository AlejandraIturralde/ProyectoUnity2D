using System.Collections;
using UnityEngine;

// Enemigo que camina entre dos puntos y embiste al jugador cuando lo tiene cerca. Autor: Marcos López
public class EnemigoPatrulla : Enemigo
{
    [Header("Patrulla")]
    [SerializeField] private Transform puntoA;
    [SerializeField] private Transform puntoB;
    [SerializeField] private float multiplicadorEmbestida = 2.5f;

    private float limiteIzquierdo;
    private float limiteDerecho;
    private float destinoX;

    public float MultiplicadorEmbestida
    {
        get { return multiplicadorEmbestida; }
        set { multiplicadorEmbestida = Mathf.Max(1f, value); }   // la embestida nunca es mas lenta que caminar
    }

    protected override void Start()
    {
        base.Start();   // busca al jugador (codigo de la clase padre)
        MultiplicadorEmbestida = multiplicadorEmbestida;

        // Guarda los limites al inicio para que no se muevan con el enemigo
        if (puntoA != null && puntoB != null)
        {
            limiteIzquierdo = Mathf.Min(puntoA.position.x, puntoB.position.x);
            limiteDerecho = Mathf.Max(puntoA.position.x, puntoB.position.x);
        }
        else
        {
            limiteIzquierdo = transform.position.x - 2f;
            limiteDerecho = transform.position.x + 2f;
        }
        destinoX = limiteDerecho;
    }

    // Va y viene entre los dos puntos
    protected override void Patrullar()
    {
        MoverHacia(destinoX, Velocidad);

        if (Mathf.Abs(transform.position.x - destinoX) < 0.2f)
            destinoX = (destinoX == limiteDerecho) ? limiteIzquierdo : limiteDerecho;
    }

    // Sigue al jugador, pero sin salirse de su zona
    protected override void Perseguir()
    {
        MoverHacia(XDentroDeLaZona(jugador.position.x), Velocidad * 1.5f);
    }

    // Embiste: corre mucho mas rapido hacia el jugador
    protected override void Atacar()
    {
        MoverHacia(XDentroDeLaZona(jugador.position.x), Velocidad * multiplicadorEmbestida);
    }

    float XDentroDeLaZona(float x)
    {
        return Mathf.Clamp(x, limiteIzquierdo, limiteDerecho);
    }

    // Al ser pisado se aplasta un momento antes de desaparecer
    protected override void AlSerDerrotado()
    {
        StartCoroutine(Aplastarse());
    }

    IEnumerator Aplastarse()
    {
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;                       // ya no choca con nada
        Vector3 escala = transform.localScale;
        transform.localScale = new Vector3(escala.x, escala.y * 0.3f, escala.z);
        transform.position += Vector3.down * 0.3f;   // queda pegado al piso

        yield return new WaitForSeconds(0.4f);
        Destroy(gameObject);
    }
}
