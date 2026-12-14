namespace AlejandraNivel1
{
using UnityEngine;

// Patrulla sobre terreno firme y gira antes de entrar en una pared o un hueco. Autor: Alejandra Iturralde
public class RobotPatrulla : EnemigoAventura
{
    private enum Estado { Derecha, Esperar, Izquierda }
    [SerializeField] private Estado estado = Estado.Derecha;
    [SerializeField] private LayerMask suelo = 8;
    private Estado siguiente;
    private float espera;
    private BoxCollider2D zona;
    protected override void Awake()
    {
        base.Awake();
        zona = GetComponent<BoxCollider2D>();
    }
    bool CaminoLibre(float direccion)
    {
        Bounds limites = zona.bounds;
        float distancia = velocidad * Time.fixedDeltaTime + 0.12f;
        var pared = Physics2D.Raycast(limites.center, Vector2.right * direccion, limites.extents.x + distancia, suelo);
        if (pared.collider != null && !pared.collider.isTrigger) return false;
        Vector2 pieDelante = new Vector2(limites.center.x + direccion * (limites.extents.x + distancia), limites.min.y + 0.15f);
        var apoyo = Physics2D.Raycast(pieDelante, Vector2.down, 0.5f, suelo);
        return apoyo.collider != null && !apoyo.collider.isTrigger && apoyo.normal.y > 0.5f;
    }
    void Girar(Estado destino)
    {
        siguiente = destino;
        estado = Estado.Esperar;
        espera = 0.45f;
    }
    protected override Vector2 CalcularDestino()
    {
        Vector2 posicion = cuerpo.position;
        switch (estado)
        {
            case Estado.Derecha:
                if (!CaminoLibre(1)) { Girar(Estado.Izquierda); break; }
                posicion.x = Mathf.MoveTowards(posicion.x, origen.x + recorrido, velocidad * Time.fixedDeltaTime);
                if (posicion.x >= origen.x + recorrido) Girar(Estado.Izquierda);
                break;
            case Estado.Izquierda:
                if (!CaminoLibre(-1)) { Girar(Estado.Derecha); break; }
                posicion.x = Mathf.MoveTowards(posicion.x, origen.x - recorrido, velocidad * Time.fixedDeltaTime);
                if (posicion.x <= origen.x - recorrido) Girar(Estado.Derecha);
                break;
            case Estado.Esperar:
                espera -= Time.fixedDeltaTime;
                if (espera <= 0) estado = siguiente;
                break;
        }
        return posicion;
    }
}


}
