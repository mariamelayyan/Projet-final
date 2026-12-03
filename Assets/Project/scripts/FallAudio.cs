using UnityEngine;

public class FallAudio : MonoBehaviour
{
    public AudioSource fallSource; 

    public void Fall() => fallSource.Play();
}
