using UnityEngine;

public class ScreamAudio : MonoBehaviour
{
    public AudioSource screamSource;

    public void Scream() => screamSource.Play();
}
