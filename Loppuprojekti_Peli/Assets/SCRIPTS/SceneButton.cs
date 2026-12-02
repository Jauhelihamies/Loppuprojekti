using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneButton : MonoBehaviour
{
    public string SceneName;
    public void Start()
    {
        Cursor.lockState = CursorLockMode.None;
    }

    public void OpenScene()
    {
        SceneManager.LoadScene(SceneName);
    }
}
