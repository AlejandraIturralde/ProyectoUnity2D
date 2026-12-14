namespace AlejandraNivel1
{
using UnityEngine;
public class PlayerCollision : MonoBehaviour
{
    public AudioClip crashSound;
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (crashSound != null)
                AudioSource.PlayClipAtPoint(crashSound, transform.position);
            if (GameManager.Instance != null) GameManager.Instance.GameOver();
        }
    }
}

}
