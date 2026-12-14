namespace AlejandraNivel1
{
using UnityEngine;

// Robot volador que recorre un arco sobre las plataformas. Autor: Alejandra Iturralde
public class RobotVolador : EnemigoAventura
{
    protected override Vector2 CalcularDestino()
    {
        float t = Time.time * velocidad;
        return origen + new Vector2(Mathf.Sin(t) * recorrido, Mathf.Sin(t * 2) * 0.6f);
    }
}

}
