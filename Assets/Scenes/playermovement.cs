using UnityEngine;
using UnityEngine.UIElements;

public class playermovement : MonoBehaviour
{
    public float forwardspped = 10f;
    public float sidespeed = 7f;
    public float impactforec = 5;
    public float impactduration = 0.3f;
    public AudioClip obstacleHitSound;

    private Rigidbody rb;
    private float impacttimer;
    private FallDetection FallDetection;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        FallDetection = GetComponent<FallDetection>();
    }

    private void FixedUpdate()
    {
        if (FallDetection != null && FallDetection.gameover)
            return;

        if (impacttimer > 0)
        {
            impacttimer -= Time.fixedDeltaTime;
            return;
        }

        float horizontal = Input.GetAxis("Horizontal");
        Vector3 movmenent = new Vector3(horizontal * sidespeed, 0, forwardspped);
        rb.linearVelocity = new Vector3(movmenent.x, rb.linearVelocity.y, movmenent.z);
    }
    // Update is called once per frame
    void Update()
    {
        
        
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("obstacle"))
        {
            if (obstacleHitSound != null)
            {
                AudioSource.PlayClipAtPoint(obstacleHitSound, transform.position);
            }

            Vector3 impactdirection = collision.contacts[0].normal;
            rb.AddForce(impactdirection * impactforec, ForceMode.Impulse);
            impacttimer = impactduration;
        }
    }
}
