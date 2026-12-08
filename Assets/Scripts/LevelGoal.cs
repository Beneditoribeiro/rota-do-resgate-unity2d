using UnityEngine;

public class LevelGoal : MonoBehaviour
{
    public string nextSceneName = "Fase2";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && GameManagerHUD.Instance != null)
        {
            GameManagerHUD.Instance.LoadNextLevel(nextSceneName);
        }
    }
}
