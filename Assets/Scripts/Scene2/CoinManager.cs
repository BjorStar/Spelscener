using UnityEngine;
using UnityEngine.SceneManagement;

public class CoinManager : MonoBehaviour
{
    int totalCoins;
    int collectedCoins;

    void Start()
    {
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;
        Debug.Log("Total coins found: " + totalCoins);
    }

    public void CollectCoin()
    {
        collectedCoins++;
        Debug.Log("Collected: " + collectedCoins + "/" + totalCoins);

        if (collectedCoins >= totalCoins && totalCoins > 0)
        {
            Debug.Log("All coins collected - loading next scene");
            if (GameManager.Instance != null)
                GameManager.Instance.LoadNextScene();
            else
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}