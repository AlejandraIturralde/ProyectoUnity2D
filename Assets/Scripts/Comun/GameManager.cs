using System;
using System.IO;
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
        if (contandoTiempo && !juegoTerminado)
            datos.TiempoJugado += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Escape))
            Application.Quit();
    }

    // Se llama cada vez que entra una escena nueva
    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        Time.timeScale = 1f;
        juegoTerminado = false;
        monedasTotales = 0;
        monedasRecogidas = 0;
        contandoTiempo = escena.name != escenaMenu && escena.name != escenaFinal;
        respaldoInicioNivel = JsonUtility.ToJson(datos);
    }

    // ---------- PUNTAJE ----------

    public void AddScore(int cantidad)
    {
        if (juegoTerminado) return;
        datos.Puntaje += cantidad;
        OnPuntajeCambiado?.Invoke(datos.Puntaje);
    }

    // ---------- VIDAS ----------

    // Quita una vida. Devuelve true si todavia le quedan vidas.
    public bool LoseLife()
    {
        if (juegoTerminado) return false;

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
        if (juegoTerminado) return;
        juegoTerminado = true;
        Time.timeScale = 0f;
        OnGameOver?.Invoke();
    }

    // Reintenta el nivel como estaba al empezarlo, con todas las vidas
    public void RestartGame()
    {
        datos = JsonUtility.FromJson<DatosPartida>(respaldoInicioNivel);
        datos.Vidas = maxVidas;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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

    // Cada moneda avisa cuando la recogen; con la ultima se pasa al siguiente nivel
    public void CoinCollected()
    {
        string escenaMonedas = SceneManager.GetActiveScene().name;
        if (escenaMonedas != "Escena2" && escenaMonedas != "Nivel 2") return;
        monedasRecogidas++;
        if (monedasRecogidas >= monedasTotales)
            CargarSiguienteEscena();
    }

    // ---------- ESCENAS Y GUARDADO ----------

    public void CargarSiguienteEscena()
    {
        string actual = SceneManager.GetActiveScene().name;
        if (actual == "Escena1" || actual == "Nivel 1") CargarEscena("Escena2");
        else if (actual == "Escena2" || actual == "Nivel 2") CargarEscena(escenaFinal);
        else Debug.LogError("No hay una salida configurada para la escena: " + actual);
    }

    public bool CargarEscena(string destino)
    {
        if (string.IsNullOrWhiteSpace(destino) || !Application.CanStreamedLevelBeLoaded(destino))
        {
            Debug.LogError("Falta incluir la escena '" + destino + "' en la lista de escenas del perfil de compilacion.");
            return false;
        }
        GuardarPartida(destino);
        Time.timeScale = 1f;
        SceneManager.LoadScene(destino, LoadSceneMode.Single);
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
        DatosPartida cargados = SistemaGuardado.Cargar();
        if (cargados == null || string.IsNullOrEmpty(cargados.EscenaActual))
            return false;

        datos = cargados;
        SceneManager.LoadScene(datos.EscenaActual);
        return true;
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaMenu);
    }

    // Adaptacion de la escena de Alejandra al mismo estado, inventario y eventos del grupo.
    public void RegistrarRecoleccion(int puntos)
    {
        if (juegoTerminado) return;
        AddScore(puntos);
        AgregarObjeto("ObjetoNivel1");
        OnObjetosCambiados?.Invoke(ObjetosRecolectados);
    }
    public bool CambiarVida(int cantidad, float intervaloDano = 0.8f)
    {
        if (juegoTerminado || (cantidad < 0 && Time.unscaledTime < siguienteDanoNivel1)) return false;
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


