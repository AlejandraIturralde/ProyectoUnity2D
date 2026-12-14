using TMPro;
using UnityEngine;

// Escena final: muestra el resumen de la partida leido desde el GameManager y permite volver al menu. Autor: Marcos Lopez
public class ResumenFinal : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textoResumen;

    void Start()
    {
        DatosPartida datos = GameManager.Instance.Datos;

        int minutos = (int)(datos.TiempoJugado / 60f);
        int segundos = (int)(datos.TiempoJugado % 60f);

        string texto = "Puntaje: " + datos.Puntaje + "\n";
        texto += "Tiempo: " + minutos.ToString("00") + ":" + segundos.ToString("00") + "\n";
        texto += "Vidas restantes: " + datos.Vidas + "\n";
        texto += "Objetos recogidos: " + datos.TotalObjetos() + "\n";

        // Lista ordenada con LINQ (del objeto que mas tiene al que menos)
        foreach (ObjetoInventario objeto in datos.ObjetosOrdenados())
            texto += "   - " + objeto.Nombre + " x" + objeto.Cantidad + "\n";

        if (textoResumen != null)
            textoResumen.text = texto;

        // El juego termino: ya no hay nada que "Continuar"
        SistemaGuardado.BorrarPartida();
    }

    public void VolverAlMenu()
    {
        GameManager.Instance.IrAlMenu();
    }
}
