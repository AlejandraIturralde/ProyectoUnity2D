using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int points = 10;
    public AudioClip collectSound;

    private bool collected = false;

    void Start()
    {
        // Le avisa al GameManager que existe una moneda mas
        GameManager.Instance.RegisterCoin();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;
            GameManager.Instance.AddScore(points);

            if (collectSound != null)
                AudioSource.PlayClipAtPoint(collectSound, Camera.main.transform.position);

            // Avisa que la recogieron (si era la ultima, se gana)
            GameManager.Instance.CoinCollected();

            Destroy(gameObject);
        }
    }
}