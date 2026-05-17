using UnityEngine;

public class MusicManagerScript : MonoBehaviour
{
    private AudioSource musicSource; // Reference to the AudioSource component that will play the music
    public AudioClip gameOverSound;
    public GameObject gameOverScreen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        musicSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        //if (gameOverScreen.activeInHierarchy)
        //{
        //    if (!musicSource.isPlaying)
        //    {
        //        musicSource.PlayOneShot(gameOverSound);
        //    }
        //}
    }
}
