using UnityEngine;

public class SwordAudio : MonoBehaviour
{
    public AudioSource withdrawSource;
    public AudioSource sheathSource;
    public AudioSource slashSource;

    public void SwordWithdraw() => withdrawSource.Play();
    public void SwordSheath()   => sheathSource.Play();
    public void Slash()         => slashSource.Play();
}