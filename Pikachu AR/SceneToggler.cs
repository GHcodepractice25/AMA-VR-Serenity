using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneToggler : MonoBehaviour 
{
public void Play()
{
SceneManager.LoadScene("ARscene");
}

public void Back()
{
SceneManager.LoadScene("StartScene");
}

public void Exit()
{
Application.Quit();
}
}

    

