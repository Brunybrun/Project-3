using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneButton : BaseScript
{
    public void LoadSceneByName()
    {
        SceneManager.LoadScene("Level 1");
    }
    public void LoadNextInBuild()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
