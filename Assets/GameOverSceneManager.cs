using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverSceneManeager : MonoBehaviour
{
    public Button ReturnButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void ReturnGame()
    {
        SceneManager.LoadScene("TitleScene");
    }
    
}
