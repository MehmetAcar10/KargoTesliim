using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public int score = 0;
    public Text scoreText;

    public SpawnManager spawnManager; // <-- Buradan eriþeceðiz

    public void DeliverBox() // Bu fonksiyonla teslim iþlemi yapýlýr
    {
        if (spawnManager != null)
        {
            spawnManager.DestroyTaggedBox(); // Kutuyu sahneden sil
            AddScore(100); // Ardýndan 100 puan ekle
        }
        else
        {
            Debug.LogWarning("ScoreManager: SpawnManager atanmamýþ!");
        }
    }

    private void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Puan: " + score);

        if (scoreText != null)
            scoreText.text = "Puan: " + score;
    }
}
