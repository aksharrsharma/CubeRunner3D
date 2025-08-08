using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using QuickPrimitives;


public class UiManager : MonoBehaviour
{
    public TMP_Text highScoreText;
    public GameObject pausePanel;
    // Start is called before the first frame update
    void Start()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score: " + highScore.ToString();
    }

    // Update is called once per frame
    void Update()
    {
       if(Input.GetKeyDown(KeyCode.Escape))
        {
         pausePanel.SetActive(true);
         pause();
        }
    }

    public void LoadSceneByName(string sceneName)
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(sceneName);


    }

    public void ExitGame()
    {

        Application.Quit();

    }

   public void pause()
   {
        Time.timeScale = 0 ;
   }

    public void resume()
    {
        Time.timeScale = 1;
    }



}

