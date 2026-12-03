using UnityEngine;

public class SlashAudio : MonoBehaviour
{
    public AudioSource slashSource;   


    public void Slash() => slashSource.Play();
}