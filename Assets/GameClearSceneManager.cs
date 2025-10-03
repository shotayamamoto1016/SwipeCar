using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameClearSceneManager : MonoBehaviour
{
    public Button TbButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void TbGame()
    {
        SceneManager.LoadScene("TitleScene");
    }
    
}
