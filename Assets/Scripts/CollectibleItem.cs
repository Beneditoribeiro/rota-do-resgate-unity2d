using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    public int points = 100;
    public ParticleSystem collectEffect;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (collectEffect != null)
            {
                Instantiate(collectEffect, transform.position, Quaternion.identity);
            }
            if (GameManagerHUD.Instance != null)
            {
                GameManagerHUD.Instance.AddCollectible(points, "+" + points + " pts");
            }
            Destroy(gameObject);
        }
    }
}
