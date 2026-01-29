using UnityEngine;

public class SFXPlayByKey : MonoBehaviour
{
    public AudioSource sfxSource;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            sfxSource.Play();
        }
    }
}
