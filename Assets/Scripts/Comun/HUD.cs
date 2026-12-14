using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD comun de los niveles: muestra vidas y puntaje escuchando los eventos del GameManager. Autor: Alejandra Iturralde
public class HUD : MonoBehaviour
{
    [Header("Puntaje")]
    [SerializeField] private TextMeshProUGUI textoPuntaje;

    [Header("Vidas (corazones)")]
    [SerializeField] private GameObject prefabCorazon;
    [SerializeField] private Transform contenedorCorazones;
    [SerializeField] private Sprite corazonLleno;
    [SerializeField] private Sprite corazonVacio;

    [Header("Game Over")]
    [SerializeField] private GameObject panelGameOver;
    [SerializeField] private TextMeshProUGUI textoPuntajeFinal;
    [SerializeField] private AudioSource musica;

    private List<Image> corazones = new List<Image>();

    // ---------- SUSCRIPCION A EVENTOS ----------

    void OnEnable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnPuntajeCambiado += ActualizarPuntaje;
        GameManager.Instance.OnVidasCambiadas += ActualizarVidas;
        GameManager.Instance.OnGameOver += MostrarGameOver;
    }

    void OnDisable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnPuntajeCambiado -= ActualizarPuntaje;
        GameManager.Instance.OnVidasCambiadas -= ActualizarVidas;
        GameManager.Instance.OnGameOver -= MostrarGameOver;
    }

    void Start()
    {
        if (panelGameOver != null)
            panelGameOver.SetActive(false);

        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Escena1")
        {
            foreach (var boton in GetComponentsInChildren<Button>(true))
            {
                if (!boton.name.ToLowerInvariant().Contains("salir")) continue;
                boton.onClick = new Button.ButtonClickedEvent();
                boton.onClick.AddListener(IrAlMenu);
            }
        }
        CrearCorazones(GameManager.Instance.MaxVidas);
        ActualizarPuntaje(GameManager.Instance.Puntaje);
        ActualizarVidas(GameManager.Instance.Vidas);
    }

    // ---------- RESPUESTAS A LOS EVENTOS ----------

    void ActualizarPuntaje(int puntaje)
    {
        if (textoPuntaje != null)
            textoPuntaje.text = "Puntaje: " + puntaje;
    }

    void ActualizarVidas(int vidas)
    {
        for (int i = 0; i < corazones.Count; i++)
        {
            if (corazonVacio != null)
                corazones[i].sprite = (i < vidas) ? corazonLleno : corazonVacio;
            else
                corazones[i].enabled = (i < vidas);
        }
    }

    void MostrarGameOver()
    {
        if (musica != null)
            musica.Stop();

        if (textoPuntajeFinal != null)
            textoPuntajeFinal.text = "Puntaje final: " + GameManager.Instance.Puntaje;

        if (panelGameOver != null)
            panelGameOver.SetActive(true);
    }

    void CrearCorazones(int cantidad)
    {
        if (prefabCorazon == null || contenedorCorazones == null) return;

        // Borra los que hayan quedado puestos a mano
        foreach (Transform hijo in contenedorCorazones)
            Destroy(hijo.gameObject);

        for (int i = 0; i < cantidad; i++)
        {
            GameObject corazon = Instantiate(prefabCorazon, contenedorCorazones);
            corazones.Add(corazon.GetComponent<Image>());
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.JuegoTerminado && Input.GetKeyDown(KeyCode.R)) Reintentar();
    }

    // ---------- BOTONES ----------

    public void Reintentar()
    {
        GameManager.Instance.RestartGame();
    }

    public void IrAlMenu()
    {
        GameManager.Instance.IrAlMenu();
    }
}

