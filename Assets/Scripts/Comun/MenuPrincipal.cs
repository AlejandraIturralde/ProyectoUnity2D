using UnityEngine;
using UnityEngine.UI;

// Menu principal: Jugar, Continuar (carga la partida guardada), Creditos y Salir. Autor: Marcos Lopez
public class MenuPrincipal : MonoBehaviour
{
    [SerializeField] private string primeraEscena = "Nivel 1";
    [SerializeField] private Button botonContinuar;
    [SerializeField] private GameObject panelCreditos;

    void Start()
    {
        // "Continuar" solo funciona si hay una partida guardada
        if (botonContinuar != null)
            botonContinuar.interactable = SistemaGuardado.ExistePartida();

        if (panelCreditos != null)
            panelCreditos.SetActive(false);
    }

    public void Jugar()
    {
        if (GameManager.Instance.EnTransicion) return;
        GameManager.Instance.NuevaPartida();
        GameManager.Instance.CargarEscena(primeraEscena);
    }

    public void Continuar()
    {
        bool cargo = GameManager.Instance.ContinuarPartida();
        if (!cargo && botonContinuar != null)
            botonContinuar.interactable = false;   // el archivo no existe o esta dañado
    }

    public void MostrarCreditos()
    {
        panelCreditos.SetActive(true);
    }

    public void OcultarCreditos()
    {
        panelCreditos.SetActive(false);
    }

    public void Salir()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

