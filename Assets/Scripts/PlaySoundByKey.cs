using UnityEngine;

public class PlaySoundByKey : MonoBehaviour
{
    public AudioSource audioSource;

    void Update()
    {
        // Nhấn Space để Play
        if (Input.GetKeyDown(KeyCode.Space))
        {
            audioSource.Play();
        }

        // Nhấn S để Stop
        if (Input.GetKeyDown(KeyCode.X))
        {
            audioSource.Stop();
        }
    }
}
