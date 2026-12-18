using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayQuit : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene("CookwareReworkLogan");
    }
    public void Quit()
    {
        Application.Quit();
    }
    public void Return()
    {
        SceneManager.LoadScene("Title");
    }
}
