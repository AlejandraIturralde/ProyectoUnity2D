namespace AlejandraNivel1
{
using UnityEngine;

// Convierte una caída fuera del mapa en derrota, sin dejar al jugador atrapado.
public class LimiteCaida : MonoBehaviour
{
    [SerializeField] private float alturaMinima = -10f;
    void Update()
    {
        if (transform.position.y < alturaMinima && GameManager.Instance != null && !GameManager.Instance.Terminada) GameManager.Instance.GameOver();
    }
}

}
