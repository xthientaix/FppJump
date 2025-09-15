using DG.Tweening;
using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] GameObject tutorialPanel;
    [SerializeField] Image blackPanel;
    public Action pause;

    private void Start()
    {
        Time.timeScale = 0f;
        tutorialPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OpenMenu();
        }
    }

    public void OpenMenu()
    {
        tutorialPanel.SetActive(!tutorialPanel.activeSelf);
        if (tutorialPanel.activeSelf)
        {
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0f;
            pause();
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1f;
            pause();
        }
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public async Task FadeInAnim()
    {
        await blackPanel.DOFade(1f, 0.5f).SetUpdate(true).AsyncWaitForCompletion();
    }

    public async Task FadeOutAnim()
    {
        await blackPanel.DOFade(0f, 0.5f).SetUpdate(true).AsyncWaitForCompletion();
    }
}
