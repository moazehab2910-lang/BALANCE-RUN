
using UnityEngine;

public class FinishLine : MonoBehaviour
{
    private bool hasWon = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("FINISH SCRIPT IS WORKING");
        Debug.Log("PLAYER TAG CHECK: " + other.tag);
        Debug.Log("Something touched the Finish Line: " + other.name);

        if (other.CompareTag("player") && !hasWon)
        {
            hasWon = true;

            FallDetection fall = other.GetComponent<FallDetection>();
            Rigidbody rb = other.GetComponent<Rigidbody>();

            if (fall != null)
            {
                fall.gameover = true;
            }

            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.constraints = RigidbodyConstraints.FreezeAll;
            }

            Debug.Log("You Win!");
            FindFirstObjectByType<GameUIManager>().ShowWin();
        }
    }
}
    