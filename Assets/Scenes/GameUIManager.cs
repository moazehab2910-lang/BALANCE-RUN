using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameUIManager : MonoBehaviour
{
    public GameObject resultPanel;
    public TextMeshProUGUI resultText;
    public AudioClip winSound;
    public AudioClip gameOverSound;

    void Start()
    {
        resultPanel.SetActive(false);
    }

    public void ShowWin()
    {
        resultPanel.SetActive(true);
        resultText.text = "YOU WIN!";

        if (winSound != null && Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(
                winSound,
                Camera.main.transform.position
            );
        }
    }

    public void ShowGameOver()
    {
        resultPanel.SetActive(true);
        resultText.text = "GAME OVER!";

        if (gameOverSound != null && Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(
                gameOverSound,
                Camera.main.transform.position
            );
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}