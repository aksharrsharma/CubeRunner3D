using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int Score = 0;
    public TMP_Text scoreText;
    public TMP_Text highScoreText;  
    public GameObject cube;
    private bool hasTriggered = false;
    public int Highscore;
    public GameObject GameOverPannl;

    void Start()
    {
        // Ensure only one instance exists
        if (instance == null)
        {
            instance = this;
          //  DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        UpdateScoreText();
        LoadHighScore();  // 👈 Load when game starts
    }

    void Update()
    {
        if (!hasTriggered && cube == null)
        {
            hasTriggered = true;
            OnCubeDestroyed();
        }
    }

    void OnCubeDestroyed()
    {
        SoundManager.Instance.audioSource.PlayOneShot(SoundManager.Instance.BlastSound);
        StartCoroutine(CallAfterDelay());
    }

    IEnumerator CallAfterDelay()
    {
        yield return new WaitForSeconds(2f);

        // Check and save high score
        if (Score > PlayerPrefs.GetInt("HighScore", 0))
        {
            PlayerPrefs.SetInt("HighScore", Score);
            PlayerPrefs.Save();
        }

        SoundManager.Instance.audioSource.PlayOneShot(SoundManager.Instance.GameOver);
        GameOverPannl.SetActive(true);
        Time.timeScale = 0;

        LoadHighScore();  
    }

    public void AddPoint()
    {
        Score++;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score :  " + Score.ToString();
        SoundManager.Instance.audioSource.PlayOneShot(SoundManager.Instance.ScoreSound);
    }

    void LoadHighScore()
    {
        Highscore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score: " + Highscore.ToString();
    }

    private void OnTriggerEnter(Collider other)
    {
        AddPoint();
        Destroy(other.gameObject);
    }
}
