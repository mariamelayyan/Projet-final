using UnityEngine;

public class ImpactAudio : MonoBehaviour
{
    public AudioSource impactSource;

    public void Impact() => impactSource.Play();
}

