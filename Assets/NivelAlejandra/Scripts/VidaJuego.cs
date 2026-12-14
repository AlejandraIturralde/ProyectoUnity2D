namespace AlejandraNivel1
{
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Conecta al personaje y sus corazones con las vidas del gestor común.
public class VidaJuego : MonoBehaviour, IDanable
{
    [Min(1)] public int vidaMaxima = 5;
    [Min(0)] public int vidaActual = 3;
    public GameObject corazonPrefab;
    public Transform contenedorVidas;
    [Min(0.1f)] public float intervaloDano = 0.8f;
    private readonly List<GameObject> corazones = new List<GameObject>();
    private GameManager gestor;
    private SpriteRenderer imagen;
    private Coroutine parpadeo;
    void OnEnable() { Conectar(); }
    void Start() { imagen = GetComponent<SpriteRenderer>(); Conectar(); }
    void Conectar()
    {
        if (gestor != null || GameManager.Instance == null) return;
        gestor = GameManager.Instance;
        gestor.OnVidaCambiada += ActualizarVidas;
        ActualizarVidas(gestor.Vidas, gestor.VidaMaxima);
    }
    void OnDisable()
    {
        if (gestor != null) gestor.OnVidaCambiada -= ActualizarVidas;
        gestor = null;
        if (imagen != null) imagen.enabled = true;
    }
    public bool RecibirDano(int cantidad) { return CambiarVida(-Mathf.Abs(cantidad)); }
    public bool CambiarVida(int cantidad)
    {
        if (gestor == null) Conectar();
        bool cambio = gestor != null && gestor.CambiarVida(cantidad, intervaloDano);
        if (cambio && cantidad < 0 && isActiveAndEnabled)
        {
            if (parpadeo != null) StopCoroutine(parpadeo);
            parpadeo = StartCoroutine(Parpadear());
        }
        return cambio;
    }
    IEnumerator Parpadear()
    {
        for (int i = 0; i < 8; i++)
        {
            if (imagen != null) imagen.enabled = !imagen.enabled;
            yield return new WaitForSecondsRealtime(0.1f);
        }
        if (imagen != null) imagen.enabled = true;
        parpadeo = null;
    }
    void ActualizarVidas(int actual, int maxima)
    {
        vidaActual = actual; vidaMaxima = maxima;
        if (corazonPrefab == null || contenedorVidas == null) return;
        while (corazones.Count < actual) corazones.Add(Instantiate(corazonPrefab, contenedorVidas));
        while (corazones.Count > actual)
        {
            int ultimo = corazones.Count - 1;
            Destroy(corazones[ultimo]); corazones.RemoveAt(ultimo);
        }
    }
}

}
