using UnityEngine;
using UnityEngine.SceneManagement;

public class ModeButton : MonoBehaviour
{
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
    }

    public void SingleButton()
    {
        SceneManager.LoadScene("SinglePlayer");
    }

    public void MultiButton()
    {
        SceneManager.LoadScene("MultiPlayer");
    }

    public void DemoButton()
    {
        SceneManager.LoadScene("TPPDemo");
    }
}
