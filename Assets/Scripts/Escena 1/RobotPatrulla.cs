namespace AlejandraNivel1
{
using UnityEngine;

// Patrulla entre los extremos del tramo seguro configurado en la escena. Autor: Alejandra Iturralde
public class RobotPatrulla : EnemigoAventura
{
    private enum Estado { Derecha, Esperar, Izquierda }
    [SerializeField] private Estado estado = Estado.Derecha;
    private Estado siguiente;
    private float espera;
    private float posicionHorizontal;

    protected override void Awake()
    {
        base.Awake();
        posicionHorizontal = origen.x;
        estado = Estado.Derecha;
    }

    void Girar(Estado destino)
    {
        siguiente = destino;
        estado = Estado.Esperar;
        espera = 0.35f;
    }

    protected override Vector2 CalcularDestino()
    {
        switch (estado)
        {
            case Estado.Derecha:
                posicionHorizontal = Mathf.MoveTowards(posicionHorizontal, origen.x + recorrido, velocidad * Time.fixedDeltaTime);
                if (posicionHorizontal >= origen.x + recorrido) Girar(Estado.Izquierda);
                break;
            case Estado.Izquierda:
                posicionHorizontal = Mathf.MoveTowards(posicionHorizontal, origen.x - recorrido, velocidad * Time.fixedDeltaTime);
                if (posicionHorizontal <= origen.x - recorrido) Girar(Estado.Derecha);
                break;
            case Estado.Esperar:
                espera -= Time.fixedDeltaTime;
                if (espera <= 0f) estado = siguiente;
                break;
        }
        // El avance propio evita depender del redondeo de MovePosition al llegar al extremo.
        return new Vector2(posicionHorizontal, origen.y);
    }
}
}
