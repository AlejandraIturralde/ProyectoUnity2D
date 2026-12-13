using System.Collections;
using UnityEngine;

// Enemigo que vigila desde su lugar y dispara proyectiles cuando el jugador entra en su rango. Autor: Marcos López
public class EnemigoTirador : Enemigo
{
    [Header("Disparo")]
    [SerializeField] private GameObject proyectilPrefab;
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private float tiempoEntreDisparos = 1.5f;
    [SerializeField] private float velocidadProyectil = 6f;
    [SerializeField] private AudioClip sonidoDisparo;

    [Header("Vigilancia")]
    [SerializeField] private float tiempoParaGirar = 2f;

    private bool disparando = false;
    private float contadorGiro = 0f;

    public float TiempoEntreDisparos
    {
        get { return tiempoEntreDisparos; }
        set { tiempoEntreDisparos = Mathf.Max(0.3f, value); }   // minimo 0.3 s para que sea esquivable
    }

    public float VelocidadProyectil
    {
        get { return velocidadProyectil; }
        set { velocidadProyectil = Mathf.Clamp(value, 1f, 20f); }
    }

    protected override void Start()
    {
        base.Start();
        TiempoEntreDisparos = tiempoEntreDisparos;
        VelocidadProyectil = velocidadProyectil;
    }

    // No camina: se voltea cada cierto tiempo para vigilar los dos lados
    protected override void Patrullar()
    {
        contadorGiro += Time.deltaTime;
        if (contadorGiro >= tiempoParaGirar)
        {
            contadorGiro = 0f;
            Vector3 escala = transform.localScale;
            escala.x = -escala.x;   // se voltea sin cambiar su tamaño
            transform.localScale = escala;
        }
    }

    // Ya vio al jugador: lo mira, pero todavia no dispara
    protected override void Perseguir()
    {
        MirarHacia(jugador.position.x);
    }

    // Jugador en rango: empieza la rafaga de disparos
    protected override void Atacar()
    {
        MirarHacia(jugador.position.x);

        if (!disparando)
            StartCoroutine(RafagaDeDisparos());
    }

    // Corrutina: dispara, espera, y repite mientras siga en estado Atacar
    IEnumerator RafagaDeDisparos()
    {
        disparando = true;

        while (EstadoActual == EstadoEnemigo.Atacar)
        {
            Disparar();
            yield return new WaitForSeconds(tiempoEntreDisparos);
        }

        disparando = false;
    }

    void Disparar()
    {
        if (proyectilPrefab == null || jugador == null) return;

        Vector3 origen = (puntoDisparo != null) ? puntoDisparo.position : transform.position;
        Vector2 direccion = (jugador.position - origen).normalized;

        GameObject bala = Instantiate(proyectilPrefab, origen, Quaternion.identity);
        Proyectil proyectil = bala.GetComponent<Proyectil>();
        if (proyectil != null)
            proyectil.Lanzar(direccion, velocidadProyectil);

        if (sonidoDisparo != null)
            AudioSource.PlayClipAtPoint(sonidoDisparo, Camera.main.transform.position);
    }
}
