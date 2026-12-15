using System;
using System.IO;
using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

// Gestor global que vive entre escenas: vidas, puntaje, inventario, tiempo y guardado; avisa los cambios con eventos. Autor: Alejandra Iturralde
[DefaultExecutionOrder(-100)]   // se crea antes que el HUD para que este pueda suscribirse
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Configuracion")]
    [SerializeField] private int maxVidas = 3;
    [SerializeField] private string escenaMenu = "MenuPrincipal";
    [SerializeField] private string escenaFinal = "EscenaFinal";

    [Header("Transicion entre escenas")]
    [SerializeField, Range(0.1f, 1f)] private float duracionFundido = 0.4f;
    private CanvasGroup pantallaFundido;
    private bool enTransicion;
    public bool EnTransicion => enTransicion;

    // ---------- EVENTOS ----------
    public event Action<int> OnPuntajeCambiado;
    public event Action<int> OnVidasCambiadas;
    public event Action OnGameOver;
    public event Action<int, int> OnVidaCambiada;
    public event Action<int> OnObjetosCambiados;
    public event Action OnDerrota { add { OnGameOver += value; } remove { OnGameOver -= value; } }
    private float siguienteDanoNivel1;

    private DatosPartida datos = new DatosPartida();
    private string respaldoInicioNivel;   // copia de los datos al empezar el nivel, para reintentar
    private bool juegoTerminado = false;
    private bool contandoTiempo = false;

    private int monedasTotales = 0;
    private int monedasRecogidas = 0;

    // ---------- PROPIEDADES ----------

    public int Puntaje { get { return datos.Puntaje; } }
    public int Vidas { get { return datos.Vidas; } }
    public int MaxVidas { get { return maxVidas; } }
    public bool JuegoTerminado { get { return juegoTerminado; } }
    public DatosPartida Datos { get { return datos; } }
    public int VidaMaxima => MaxVidas;
    public bool Terminada => JuegoTerminado;
    public int ObjetosRecolectados => datos.CantidadDe("ObjetoNivel1");

    // ---------- CICLO DE UNITY ----------

    void Awake()
    {
        // Solo puede haber uno: si ya existe otro (de una escena anterior), este se destruye
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        datos.Vidas = maxVidas;
    }

    void OnEnable()
    {
        if (Instance == this) SceneManager.sceneLoaded += AlCargarEscena;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    void Start()
    {
        if (Instance != this) return;   // es un duplicado que se va a destruir

        // Prepara la primera escena del juego
        AlCargarEscena(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    void Update()
    {
        if (contandoTiempo && !juegoTerminado && !enTransicion)
            datos.TiempoJugado += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Escape))
            Application.Quit();
    }

    // Se llama cada vez que entra una escena nueva
    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        Time.timeScale = enTransicion ? 0f : 1f;
        juegoTerminado = false;
        monedasTotales = 0;
        monedasRecogidas = 0;
        contandoTiempo = escena.name != escenaMenu && escena.name != escenaFinal;
        respaldoInicioNivel = JsonUtility.ToJson(datos);
    }

    // ---------- PUNTAJE ----------

    public void AddScore(int cantidad)
    {
        if (juegoTerminado || enTransicion) return;
        datos.Puntaje += cantidad;
        OnPuntajeCambiado?.Invoke(datos.Puntaje);
    }

    // ---------- VIDAS ----------

    // Quita una vida. Devuelve true si todavia le quedan vidas.
    public bool LoseLife()
    {
        if (juegoTerminado || enTransicion) return false;

        datos.Vidas--;
        OnVidasCambiadas?.Invoke(datos.Vidas);
        OnVidaCambiada?.Invoke(datos.Vidas, maxVidas);

        if (datos.Vidas <= 0)
        {
            GameOver();
            return false;
        }
        return true;
    }

    public void GameOver()
    {
        if (juegoTerminado || enTransicion) return;
        juegoTerminado = true;
        Time.timeScale = 0f;
        OnGameOver?.Invoke();
    }

    // Reintenta el nivel como estaba al empezarlo, con todas las vidas
    public void RestartGame()
    {
        if (enTransicion) return;
        datos = JsonUtility.FromJson<DatosPartida>(respaldoInicioNivel);
        datos.Vidas = maxVidas;
        CargarEscena(SceneManager.GetActiveScene().name, false);
    }

    // ---------- INVENTARIO Y MONEDAS ----------

    public void AgregarObjeto(string nombre)
    {
        datos.AgregarObjeto(nombre, 1);
    }

    // Cada moneda se registra sola al empezar el nivel
    public void RegisterCoin()
    {
        monedasTotales++;
    }

    // Cuenta las monedas del nivel; la partida termina al llegar a la salida con la llave.
    public void CoinCollected()
    {
        string escenaMonedas = SceneManager.GetActiveScene().name;
        if (escenaMonedas != "Escena2" && escenaMonedas != "Nivel 2") return;
        monedasRecogidas++;
    }

    // ---------- ESCENAS Y GUARDADO ----------

    public void CargarSiguienteEscena()
    {
        string actual = SceneManager.GetActiveScene().name;
        if (actual == "Escena1" || actual == "Nivel 1") CargarEscena("Escena2");
        else if (actual == "Escena2" || actual == "Nivel 2") CargarEscena(escenaFinal);
        else Debug.LogError("No hay una salida configurada para la escena: " + actual);
    }

    public bool CargarEscena(string destino, bool guardar = true)
    {
        if (enTransicion) return false;
        if (string.IsNullOrWhiteSpace(destino) || !Application.CanStreamedLevelBeLoaded(destino))
        {
            Debug.LogError("Falta incluir la escena '" + destino + "' en la lista de escenas del perfil de compilacion.");
            return false;
        }
        if (guardar) GuardarPartida(destino);
        enTransicion = true;
        StartCoroutine(CambiarConFundido(destino));
        return true;
    }
    // Guarda la partida para que "Continuar" empiece en la escena indicada
    public void GuardarPartida(string escenaParaContinuar)
    {
        datos.EscenaActual = escenaParaContinuar;
        SistemaGuardado.Guardar(datos);
    }

    public void NuevaPartida()
    {
        datos = new DatosPartida();
        datos.Vidas = maxVidas;
        SistemaGuardado.BorrarPartida();
    }

    // Devuelve false si no hay una partida guardada que se pueda usar
    public bool ContinuarPartida()
    {
        if (enTransicion) return false;
        DatosPartida cargados = SistemaGuardado.Cargar();
        if (cargados == null || string.IsNullOrEmpty(cargados.EscenaActual))
            return false;

        if (!Application.CanStreamedLevelBeLoaded(cargados.EscenaActual)) return false;
        datos = cargados;
        return CargarEscena(datos.EscenaActual, false);
    }

    public void IrAlMenu()
    {
        CargarEscena(escenaMenu, false);
    }


    // La cortina persiste con el gestor y usa tiempo real aunque el juego este pausado.
    private void PrepararFundido()
    {
        if (pantallaFundido != null) return;
        var cortina = new GameObject("Fundido entre escenas", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasGroup), typeof(GraphicRaycaster));
        cortina.transform.SetParent(transform, false);
        var canvas = cortina.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32767;
        pantallaFundido = cortina.GetComponent<CanvasGroup>();
        pantallaFundido.alpha = 0f;
        pantallaFundido.blocksRaycasts = false;
        var fondo = new GameObject("Fondo negro", typeof(RectTransform), typeof(Image));
        fondo.transform.SetParent(cortina.transform, false);
        var rect = fondo.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        fondo.GetComponent<Image>().color = Color.black;
    }

    private IEnumerator Fundir(float desde, float hasta)
    {
        float tiempo = 0f;
        while (tiempo < duracionFundido)
        {
            tiempo += Time.unscaledDeltaTime;
            float avance = Mathf.SmoothStep(0f, 1f, tiempo / duracionFundido);
            pantallaFundido.alpha = Mathf.Lerp(desde, hasta, avance);
            yield return null;
        }
        pantallaFundido.alpha = hasta;
    }

    private IEnumerator CambiarConFundido(string destino)
    {
        PrepararFundido();
        pantallaFundido.blocksRaycasts = true;
        Time.timeScale = 0f;
        yield return Fundir(0f, 1f);
        var carga = SceneManager.LoadSceneAsync(destino, LoadSceneMode.Single);
        while (!carga.isDone) yield return null;
        // Deja que Start prepare el HUD y la camara antes de descubrir la escena.
        yield return null;
        yield return Fundir(1f, 0f);
        pantallaFundido.blocksRaycasts = false;
        enTransicion = false;
        Time.timeScale = 1f;
    }

    // Adaptacion de la escena de Alejandra al mismo estado, inventario y eventos del grupo.
    public void RegistrarRecoleccion(int puntos)
    {
        if (juegoTerminado || enTransicion) return;
        AddScore(puntos);
        AgregarObjeto("ObjetoNivel1");
        OnObjetosCambiados?.Invoke(ObjetosRecolectados);
    }
    public bool CambiarVida(int cantidad, float intervaloDano = 0.8f)
    {
        if (juegoTerminado || enTransicion || (cantidad < 0 && Time.unscaledTime < siguienteDanoNivel1)) return false;
        int nueva = Mathf.Clamp(datos.Vidas + cantidad, 0, maxVidas);
        if (nueva == datos.Vidas) return false;
        datos.Vidas = nueva;
        if (cantidad < 0) siguienteDanoNivel1 = Time.unscaledTime + Mathf.Max(0.1f, intervaloDano);
        OnVidasCambiadas?.Invoke(datos.Vidas);
        OnVidaCambiada?.Invoke(datos.Vidas, maxVidas);
        if (datos.Vidas == 0) GameOver();
        return true;
    }
    public void SalirJuego() { IrAlMenu(); }
}


