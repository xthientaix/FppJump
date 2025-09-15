using DG.Tweening;
using System.Threading.Tasks;
using UnityEngine;

public class UiButton : MonoBehaviour
{
    [SerializeField] GameObject offPanel;
    [SerializeField] GameObject onPanel;

    [SerializeField] GameObject backButton;

    public async void Action()
    {
        await ShrinkEffect(offPanel);
        onPanel.SetActive(true);
    }

    private async Task ShrinkEffect(GameObject gameObject)
    {
        if (backButton != null)
        {
            backButton.SetActive(false);

            await gameObject.GetComponent<RectTransform>().DOScale(0.6f, 0.1f).SetUpdate(true).AsyncWaitForCompletion();
            gameObject.SetActive(false);
            gameObject.GetComponent<RectTransform>().localScale = Vector3.one;

            backButton.SetActive(true);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
