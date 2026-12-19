using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public int coincount = 0;
    public TextMeshProUGUI coinText;
    public AudioClip coinSound; 
    public void addcoin()
    {
        coincount++;
        coinText.text = "Coins: " + coincount;
        Debug.Log("cions:"+ coincount);

        if (coinSound != null && Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(coinSound, Camera.main.transform.position);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
