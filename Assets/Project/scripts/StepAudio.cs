using UnityEngine;

public class StepAudio : MonoBehaviour
{
    public AudioSource walkSource;
    public AudioSource runSource;

    public void WalkStep() => walkSource.Play();
    public void RunStep()  => runSource.Play();
}
