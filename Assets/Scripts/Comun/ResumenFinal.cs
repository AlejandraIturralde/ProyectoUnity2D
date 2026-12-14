using System.Linq;
using TMPro;
using UnityEngine;

// Muestra los datos reales de la partida en la pantalla final. Autor: Marcos Lopez
public class ResumenFinal : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textoPuntaje;
    [SerializeField] private TextMeshProUGUI textoTiempo;
    [SerializeField] private TextMeshProUGUI textoVidas;
    [SerializeField] private TextMeshProUGUI textoObjetos;
    [SerializeField] private TextMeshProUGUI textoInventario;

    void Start()
    {
        if (GameManager.Instance == null) return;
        DatosPartida datos = GameManager.Instance.Datos;
        int minutos = Mathf.FloorToInt(datos.TiempoJugado / 60f);
        int segundos = Mathf.FloorToInt(datos.TiempoJugado % 60f);
        if (textoPuntaje != null) textoPuntaje.text = datos.Puntaje.ToString();
        if (textoTiempo != null) textoTiempo.text = minutos.ToString("00") + ":" + segundos.ToString("00");
        if (textoVidas != null) textoVidas.text = datos.Vidas.ToString();
        if (textoObjetos != null) textoObjetos.text = datos.TotalObjetos().ToString();
        if (textoInventario != null)
        {
            var grupos = datos.Objetos
                .GroupBy(o => o.Nombre == "ObjetoNivel1" || o.Nombre == "Moneda" ? "Monedas" : o.Nombre)
                .OrderByDescending(g => g.Sum(o => o.Cantidad))
                .Select(g => g.Key + " x" + g.Sum(o => o.Cantidad));
            textoInventario.text = string.Join("   |   ", grupos);
        }
        SistemaGuardado.BorrarPartida();
    }
    public void VolverAlMenu()
    {
        if (GameManager.Instance != null) GameManager.Instance.IrAlMenu();
    }
}
