using UnityEngine;

public class Gate : MonoBehaviour
{
    [SerializeField] private UIController UI;
    [SerializeField] private Transform firstPos;
    [SerializeField] private PlayerTPPCamera TPPCamera;

    private async void OnTriggerEnter(Collider other)
    {
        Debug.Log("Gate");

        Time.timeScale = 0;
        TPPCamera.Pause();
        await UI.FadeInAnim();
        other.transform.GetComponent<CharacterController>().enabled = false;
        other.transform.SetPositionAndRotation(firstPos.position, Quaternion.identity);
        other.transform.GetComponent<CharacterController>().enabled = true;
        await UI.FadeOutAnim();
        TPPCamera.Pause();
        Time.timeScale = 1;
    }
}
