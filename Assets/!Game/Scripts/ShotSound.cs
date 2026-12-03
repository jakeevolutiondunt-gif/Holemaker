using UnityEngine;

public class ShotSound : MonoBehaviour
{
    public AudioSource shootAudioSource;
    public AudioClip shootSound;

    public void Shoot()
    {
        shootAudioSource.PlayOneShot(shootSound);
    }
}
