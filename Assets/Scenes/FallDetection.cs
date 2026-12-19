using UnityEngine;
using TMPro;

public class FallDetection : MonoBehaviour
{
    public float fallLimit = -5f;
    public int lives = 3;
    public bool gameover = false;

    public TextMeshProUGUI livesText;
    public AudioClip fallSound;

    private bool hasFallen = false;
    private bool fallSoundPlayed = false;
    private Vector3 startposition;
    private Rigidbody rb;

    void Start()
    {
        startposition = transform.position;
        rb = GetComponent<Rigidbody>();

        UpdateLivesText();
    }

    void Update()
    {
        if (gameover)
            return;

        if (transform.position.y < 0.3f && !fallSoundPlayed)
        {
            fallSoundPlayed = true;

            if (fallSound != null && Camera.main != null)
            {
                AudioSource.PlayClipAtPoint(
                    fallSound,
                    Camera.main.transform.position
                );
            }
        }

            if (transform.position.y < fallLimit && !hasFallen)
           {
            
            hasFallen = true;
            lives--;
            Debug.Log("CURRENT LIVES = " + lives);
            Debug.Log("TEXT OBJECT = " + livesText.text);

            UpdateLivesText();

            Debug.Log("Lives remaining: " + lives);

            if (lives > 0)
            {
                transform.position = startposition;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                hasFallen = false;
                fallSoundPlayed = false;
            }
            else
            {
                gameover = true;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.constraints = RigidbodyConstraints.FreezeAll;

                UpdateLivesText();
                Debug.Log("Game Over!");
                FindFirstObjectByType<GameUIManager>().ShowGameOver();
            }
        }
    }

    public void HitBomb()
    {
        if (gameover || hasFallen)
            return;

        hasFallen = true;
        lives--;
        Debug.Log("BOMB HIT! Lives = " + lives);

        UpdateLivesText();

        if (lives > 0)
        {
            transform.position = startposition;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            hasFallen = false;
            fallSoundPlayed = false;
        }
        else
        {
            gameover = true;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.FreezeAll;

            UpdateLivesText();

            FindFirstObjectByType<GameUIManager>().ShowGameOver();
        }
    }

    void UpdateLivesText()
    {
        if (lives <= 0)
        {
            livesText.text = "Game Over!";
        }
        else
        {
            livesText.text = "Lives: " + lives;
        }
    }
}