using UnityEngine;

public class MusicScript : MonoBehaviour
{

    [SerializeField]
    AudioSource music;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        music.Play();
    }


    public void stopMusic()
    {
        music.Stop();
    }

    public void pauseMusic()
    {
        music.Pause();
    }

    public void unpauseMusic()
    {
        music.UnPause();
    }
}
