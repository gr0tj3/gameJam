using UnityEngine;
using UnityEngine.SceneManagement;


public class StartMenuController : MonoBehaviour
{
    public void OnStartClick()
    {
        SceneManager.LoadScene("Game Scene"); //currently to demo scene, will change later
    }

    public void OnExitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }


    public void OnGoBack()
    {
        SceneManager.LoadScene("Menu Scene");
    }

    public void OnExplanation()
    {
        SceneManager.LoadScene("Explain");
    }

    public void Home()
    {
        SceneManager.LoadScene("Menu Scene");
    }
}
