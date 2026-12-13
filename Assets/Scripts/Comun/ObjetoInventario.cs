using System;
using UnityEngine;

// Un tipo de objeto del inventario con su cantidad; es [Serializable] para poder guardarlo en JSON. Autor: Marcos López
[Serializable]
public class ObjetoInventario
{
    [SerializeField] private string nombre;
    [SerializeField] private int cantidad;

    public string Nombre
    {
        get { return nombre; }
    }

    public int Cantidad
    {
        get { return cantidad; }
        set { cantidad = Mathf.Max(0, value); }   // nunca negativa
    }

    public ObjetoInventario(string nombre, int cantidad)
    {
        this.nombre = nombre;
        Cantidad = cantidad;
    }
}
