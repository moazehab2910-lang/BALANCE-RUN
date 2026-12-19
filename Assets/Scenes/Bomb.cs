using UnityEngine;
using System.Collections;

public class Bomb : MonoBehaviour
{
    public AudioClip explosionSound;
    public ParticleSystem explosionEffect;

    private bool canTrigger = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!canTrigger)
            return;

        FallDetection fall =
            other.GetComponentInParent<FallDetection>();

        if (fall == null)
            return;

        canTrigger = false;

        if (explosionEffect != null)
        {
            ParticleSystem effect = Instantiate(
                explosionEffect,
                transform.position,
                Quaternion.identity
            );

            effect.Play(true);
            effect.Emit(30);

            var main = effect.main;

            Destroy(
                effect.gameObject,
                main.duration + main.startLifetime.constantMax + 1f
            );
        }

        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(
                explosionSound,
                transform.position
            );
        }

        StartCoroutine(ApplyBombHit(fall));
    }

    private IEnumerator ApplyBombHit(FallDetection fall)
    {
        yield return new WaitForSeconds(0.8f);

        fall.HitBomb();

        yield return new WaitForSeconds(0.3f);

        canTrigger = true;
    }
}