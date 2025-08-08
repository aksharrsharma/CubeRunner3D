using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    public AudioSource audioSource;
    public AudioClip clickSound;
    public AudioClip GameOver;
    public AudioClip BlastSound;
    public AudioClip ScoreSound;
    public AudioClip JumpSound;

    void Awake()
    {
        // Ensure only one instance exists
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject); 
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void PlayClickSound()
    {
        audioSource.PlayOneShot(clickSound);
    }

    
}
