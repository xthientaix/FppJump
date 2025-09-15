using DG.Tweening;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class UI : MonoBehaviour
{
    [SerializeField] private GameObject crosshair;
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject deadPanel;
    [SerializeField] private GameObject youDiePanel;
    [SerializeField] private GameObject completePanel;
    [SerializeField] private GameObject pausePanel;

    [SerializeField] private GameObject button;
    [SerializeField] private GameObject tutorial;
    [SerializeField] private GameObject difficulty;

    public TextMeshProUGUI time;
    public TextMeshProUGUI yourTime;
    public TextMeshProUGUI lowestTime;

    private void Start()
    {
        startPanel.SetActive(true);
        button.SetActive(true);
        tutorial.SetActive(false);

        difficulty.SetActive(false);
        crosshair.SetActive(false);
        youDiePanel.SetActive(false);
        deadPanel.SetActive(false);
        completePanel.SetActive(false);
        pausePanel.SetActive(false);
        time.gameObject.SetActive(false);
    }

    public void StartGame()
    {
        startPanel.SetActive(false);
        crosshair.SetActive(true);
        time.gameObject.SetActive(true);
    }

    public async Task PauseAndResumePanel(bool pause)
    {
        if (!pause)
        {
            GameObject panel = pausePanel.transform.Find("Panel").gameObject;
            await panel.GetComponent<RectTransform>().DOScale(0.6f, 0.2f).SetUpdate(true).AsyncWaitForCompletion();
            pausePanel.SetActive(false);
            panel.GetComponent<RectTransform>().localScale = Vector3.one;

        }
        else
        {
            pausePanel.SetActive(pause);
        }

    }

    public void OnCompletePanel()
    {
        completePanel.SetActive(true);
        crosshair.SetActive(false);
        time.gameObject.SetActive(false);
    }

    public void OnDeadPanel()
    {
        deadPanel.SetActive(true);
        crosshair.SetActive(false);
        Invoke(nameof(SwitchYouDiePanel), 0.5f);
    }

    public void OffDeadPanel()
    {
        SwitchYouDiePanel();
        deadPanel.SetActive(false);
        crosshair.SetActive(true);
    }

    public bool CheckPanel()
    {
        return startPanel.activeSelf || deadPanel.activeSelf || completePanel.activeSelf;
    }

    private void SwitchYouDiePanel()
    {
        youDiePanel.SetActive(!youDiePanel.activeSelf);
    }
}
