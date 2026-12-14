using UnityEngine;
using UnityEngine.SceneManagement;


// Carga la siguiente escena cuando el jugador toca la salida. Autor: Alejandra Iturralde
public class CambioEscena : MonoBehaviour
{
    [SerializeField] private string siguienteEscena = "Escena2";
    private bool entrando;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (entrando || !otro.CompareTag("Player"))
            return;

        if (!Application.CanStreamedLevelBeLoaded(siguienteEscena))
        {
            Debug.LogError("Falta incluir " + siguienteEscena + " en la lista de escenas.", this);
            return;
        }
        entrando = true;
        if (GameManager.Instance != null) GameManager.Instance.GuardarPartida(siguienteEscena);
        Time.timeScale = 1f;
        SceneManager.LoadScene(siguienteEscena);
    }
}
