using System.Collections;
using UnityEngine;

public class MusicTrigger : MonoBehaviour
{
    [SerializeField] private AudioSource firstMusic;
    [SerializeField] private AudioSource secondMusic;
    [SerializeField] private float fadeDuration = 2f;

    private bool triggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered || !other.CompareTag("Player")) return;

        triggered = true;
        StartCoroutine(Crossfade());
    }

    private IEnumerator Crossfade()
    {
        float firstStart = firstMusic.volume;
        float secondTarget = secondMusic.volume;

        secondMusic.volume = 0f;
        secondMusic.Play();

        for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
        {
            float progress = t / fadeDuration;
            firstMusic.volume = Mathf.Lerp(firstStart, 0f, progress);
            secondMusic.volume = Mathf.Lerp(0f, secondTarget, progress);
            yield return null;
        }

        firstMusic.Stop();
        secondMusic.volume = secondTarget;
    }
}