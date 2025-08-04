using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    
    public void StartGame()
    {
       SceneManager.LoadScene("SampleScene");
    }

    public void QuitGame()
        {
            SceneManager.LoadScene("PauseMenu");
        }
}