using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Datos de la partida que se guardan en JSON: puntaje, vidas, escena, tiempo e inventario. Autor: Marcos López
[Serializable]
public class DatosPartida
{
    [SerializeField] private int puntaje = 0;
    [SerializeField] private int vidas = 3;
    [SerializeField] private string escenaActual = "";
    [SerializeField] private float tiempoJugado = 0f;

    // Se usa List y no Dictionary porque JsonUtility no sabe guardar diccionarios
    [SerializeField] private List<ObjetoInventario> objetos = new List<ObjetoInventario>();

    // ---------- PROPIEDADES ----------

    public int Puntaje
    {
        get { return puntaje; }
        set { puntaje = Mathf.Max(0, value); }
    }

    public int Vidas
    {
        get { return vidas; }
        set { vidas = Mathf.Max(0, value); }
    }

    public string EscenaActual
    {
        get { return escenaActual; }
        set { escenaActual = value ?? ""; }
    }

    public float TiempoJugado
    {
        get { return tiempoJugado; }
        set { tiempoJugado = Mathf.Max(0f, value); }
    }

    // Solo lectura: para agregar objetos hay que usar AgregarObjeto()
    public IReadOnlyList<ObjetoInventario> Objetos
    {
        get { return objetos; }
    }

    // ---------- INVENTARIO (colecciones + LINQ) ----------

    public void AgregarObjeto(string nombre, int cantidad = 1)
    {
        // Busca si ya hay un objeto con ese nombre
        ObjetoInventario existente = objetos.FirstOrDefault(o => o.Nombre == nombre);

        if (existente != null)
            existente.Cantidad += cantidad;
        else
            objetos.Add(new ObjetoInventario(nombre, cantidad));
    }

    public bool TieneObjeto(string nombre)
    {
        return objetos.Any(o => o.Nombre == nombre && o.Cantidad > 0);
    }

    public int CantidadDe(string nombre)
    {
        return objetos.Where(o => o.Nombre == nombre).Sum(o => o.Cantidad);
    }

    // Suma de todas las unidades (para el resumen de la escena final)
    public int TotalObjetos()
    {
        return objetos.Sum(o => o.Cantidad);
    }

    // Objetos del que mas tiene al que menos (para mostrarlos en la escena final)
    public List<ObjetoInventario> ObjetosOrdenados()
    {
        return objetos.OrderByDescending(o => o.Cantidad).ToList();
    }
}
