namespace AlejandraNivel1
{
using TMPro;
using UnityEngine;

// Actualiza el HUD existente por eventos y muestra la derrota.
public class HUDJuego : MonoBehaviour
{
    [SerializeField] private TMP_Text puntaje;
    [SerializeField] private GameObject panelDerrota;
    [SerializeField] private GameObject corazones;
    [SerializeField] private AudioSource musica;
    private GameManager gestor;
    private Sprite tablaPuntaje;
    void OnEnable() { Conectar(); }
    void Start() { Conectar(); }
    void Conectar()
    {
        if (gestor != null || GameManager.Instance == null) return;
        gestor = GameManager.Instance;
        gestor.OnPuntajeCambiado += ActualizarPuntaje;
        gestor.OnDerrota += MostrarDerrota;
        ConfigurarPuntaje();
        ActualizarPuntaje(gestor.Puntaje);
        foreach (var boton in GetComponentsInChildren<UnityEngine.UI.Button>(true))
        {
            if (!boton.name.ToLowerInvariant().Contains("salir")) continue;
            boton.onClick = new UnityEngine.UI.Button.ButtonClickedEvent();
            boton.onClick.AddListener(gestor.SalirJuego);
        }
        if (panelDerrota != null) panelDerrota.SetActive(false);
        if (corazones != null) corazones.SetActive(true);
    }
    void OnDisable()
    {
        if (gestor == null) return;
        gestor.OnPuntajeCambiado -= ActualizarPuntaje;
        gestor.OnDerrota -= MostrarDerrota;
        gestor = null;
    }
    void Update()
    {
        if (gestor != null && gestor.Terminada && Input.GetKeyDown(KeyCode.R)) gestor.RestartGame();
    }
    void ConfigurarPuntaje()
    {
        if (puntaje == null) return;
        puntaje.enableAutoSizing = false;
        puntaje.fontSize = 22;
        puntaje.fontStyle = FontStyles.Bold;
        puntaje.color = new Color32(255, 241, 204, 255);
        puntaje.alignment = TextAlignmentOptions.Center;
        puntaje.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        puntaje.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        puntaje.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        puntaje.rectTransform.anchoredPosition = Vector2.zero;
        puntaje.rectTransform.sizeDelta = new Vector2(126, 48);
        var panel = puntaje.transform.parent as RectTransform;
        if (panel != null && panel.name == "PanelPuntaje")
        {
            panel.sizeDelta = new Vector2(152, 62);
            panel.anchoredPosition = new Vector2(18, -14);
            var fondo = panel.GetComponent<UnityEngine.UI.Image>();
            if (fondo != null && fondo.sprite != null)
            {
                fondo.enabled = true;
                fondo.color = Color.white;
                // El letrero original incluye un poste; para el HUD usamos solamente la tabla.
                if (tablaPuntaje == null)
                {
                    var original = fondo.sprite;
                    var rect = original.rect;
                    rect.y += rect.height * 7f / 18f;
                    rect.height *= 11f / 18f;
                    tablaPuntaje = Sprite.Create(original.texture, rect, new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(4, 3, 4, 3));
                }
                fondo.sprite = tablaPuntaje;
                fondo.type = UnityEngine.UI.Image.Type.Sliced;
                fondo.pixelsPerUnitMultiplier = 1;
            }
            var icono = panel.Find("IconoPuntaje");
            if (icono != null) icono.gameObject.SetActive(false);
        }
    }
    void ActualizarPuntaje(int valor) { if (puntaje != null) puntaje.text = "<size=11>PUNTOS</size>\n<size=22>" + valor + "</size>"; }
    void OnDestroy() { if (tablaPuntaje != null) Destroy(tablaPuntaje); }
    void MostrarDerrota()
    {
        if (musica != null) musica.Stop();
        if (corazones != null) corazones.SetActive(false);
        if (panelDerrota != null) panelDerrota.SetActive(true);
    }
}






}
