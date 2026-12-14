namespace AlejandraNivel1
{
using UnityEngine;

// Base de enemigos resistentes: todo contacto con IDanable causa daño. Autor: Alejandra Iturralde
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public abstract class EnemigoAventura : MonoBehaviour
{
    [SerializeField, Min(0.1f)] protected float velocidad = 1.5f;
    [SerializeField, Min(0.2f)] protected float recorrido = 2f;
    protected Vector2 origen;
    protected Rigidbody2D cuerpo;
    protected SpriteRenderer imagen;
    protected virtual void Awake()
    {
        origen = transform.position;
        cuerpo = GetComponent<Rigidbody2D>();
        cuerpo.bodyType = RigidbodyType2D.Kinematic;
        cuerpo.gravityScale = 0;
        cuerpo.interpolation = RigidbodyInterpolation2D.Interpolate;
        GetComponent<BoxCollider2D>().isTrigger = true;
        imagen = GetComponent<SpriteRenderer>();
    }
    protected virtual void FixedUpdate()
    {
        if (Time.timeScale == 0) return;
        Vector2 destino = CalcularDestino();
        if (imagen != null && Mathf.Abs(destino.x - cuerpo.position.x) > 0.001f) imagen.flipX = destino.x < cuerpo.position.x;
        cuerpo.MovePosition(destino);
    }
    protected abstract Vector2 CalcularDestino();
    void OnTriggerStay2D(Collider2D otro)
    {
        foreach (var componente in otro.GetComponentsInParent<MonoBehaviour>())
            if (componente is IDanable danable) { danable.RecibirDano(1); break; }
    }
}

}
