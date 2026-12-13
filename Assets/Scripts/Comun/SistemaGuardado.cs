using System;
using System.IO;
using UnityEngine;

// Guarda y carga la partida en un archivo JSON, manejando el caso de archivo inexistente o dañado. Autor: Marcos López
public static class SistemaGuardado
{
    private const string NombreArchivo = "partida.json";

    // Carpeta que Unity da para guardar datos del jugador en cada sistema operativo
    private static string Ruta
    {
        get { return Path.Combine(Application.persistentDataPath, NombreArchivo); }
    }

    // El boton "Continuar" del menu puede usar esto para activarse o no
    public static bool ExistePartida()
    {
        return File.Exists(Ruta);
    }

    public static bool Guardar(DatosPartida datos)
    {
        try
        {
            string json = JsonUtility.ToJson(datos, true);
            File.WriteAllText(Ruta, json);
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError("No se pudo guardar la partida: " + e.Message);
            return false;
        }
    }

    // Devuelve la partida guardada, o null si no hay una que se pueda usar
    public static DatosPartida Cargar()
    {
        try
        {
            string json = File.ReadAllText(Ruta);
            DatosPartida datos = JsonUtility.FromJson<DatosPartida>(json);

            if (datos == null)
            {
                Debug.LogWarning("El archivo de guardado esta vacio.");
                return null;
            }
            return datos;
        }
        catch (FileNotFoundException)
        {
            // Normal la primera vez que se juega
            Debug.Log("Todavia no hay partida guardada.");
            return null;
        }
        catch (ArgumentException e)
        {
            // JsonUtility lanza ArgumentException cuando el JSON esta dañado
            Debug.LogWarning("El archivo de guardado esta dañado: " + e.Message);
            return null;
        }
        catch (IOException e)
        {
            Debug.LogError("No se pudo leer la partida: " + e.Message);
            return null;
        }
    }

    // Para el boton "Jugar" (partida nueva)
    public static void BorrarPartida()
    {
        try
        {
            if (File.Exists(Ruta))
                File.Delete(Ruta);
        }
        catch (IOException e)
        {
            Debug.LogError("No se pudo borrar la partida: " + e.Message);
        }
    }
}
