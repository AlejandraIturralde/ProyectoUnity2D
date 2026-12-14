namespace AlejandraNivel1
{
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Objetivo de la escena 1: reunir diez objetos y alcanzar la bandera.
public class MetaAventura : MonoBehaviour
{
    [SerializeField, Min(1)] private int objetosNecesarios = 10;
    [SerializeField] private string siguienteEscena = "Escena2";
    [SerializeField] private TMP_Text textoObjetivo;
    private GameManager gestor;
    private int objetosIniciales;
    private bool completado;
    private bool mostrandoAviso;
    void Start()
    {
        gestor = GameManager.Instance;
        if (gestor == null) return;
        objetosIniciales = gestor.ObjetosRecolectados;
        gestor.OnObjetosCambiados += ActualizarObjetivo;
        ActualizarObjetivo(gestor.ObjetosRecolectados);
    }
    void OnDestroy() { if (gestor != null) gestor.OnObjetosCambiados -= ActualizarObjetivo; }
    void ActualizarObjetivo(int objetos)
    {
        if (completado || mostrandoAviso || textoObjetivo == null) return;
        int recogidos = Mathf.Max(0, objetos - objetosIniciales);
        textoObjetivo.text = recogidos >= objetosNecesarios ? "¡Salida abierta! Llega a la bandera →" : "AVENTURA DE LAS NUBES · Objetos: " + recogidos + "/" + objetosNecesarios + " · Llega a la bandera →";
    }
    void OnTriggerEnter2D(Collider2D otro)
    {
        if (!otro.CompareTag("Player") || completado || gestor == null || gestor.Terminada) return;
        if (gestor.ObjetosRecolectados - objetosIniciales < objetosNecesarios)
        {
            if (!mostrandoAviso) StartCoroutine(Avisar());
            return;
        }
        completado = true;
        StartCoroutine(Completar());
    }
    IEnumerator Avisar()
    {
        mostrandoAviso = true;
        if (textoObjetivo != null) textoObjetivo.text = "Necesitas 10 objetos. Explora las plataformas de nubes.";
        yield return new WaitForSeconds(2);
        mostrandoAviso = false;
        ActualizarObjetivo(gestor.ObjetosRecolectados);
    }
    IEnumerator Completar()
    {
        if (textoObjetivo != null) textoObjetivo.text = "¡Escena 1 completada!";
        yield return new WaitForSeconds(1);
        if (Application.CanStreamedLevelBeLoaded(siguienteEscena))
        {
            gestor.GuardarPartida(siguienteEscena);
            SceneManager.LoadScene(siguienteEscena);
        }
        else
        {
            if (textoObjetivo != null) textoObjetivo.text = "¡Nivel completado! · Puntaje: " + gestor.Puntaje + " · R para volver a jugar";
            Time.timeScale = 0;
        }
    }
    void Update() { if (completado && Input.GetKeyDown(KeyCode.R) && gestor != null) gestor.RestartGame(); }
}



}
