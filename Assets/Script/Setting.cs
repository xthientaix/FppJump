using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Setting : MonoBehaviour
{
    static public float mouseSen;
    [SerializeField] Slider mouseSenSlider;

    static public string difficultMode;
    [SerializeField] TextMeshProUGUI difficultText;


    private void Awake()
    {
        //load mousesen
        if (PlayerPrefs.HasKey("mouseSen"))
        {
            LoadMouseSen();
        }
        else
        {
            PlayerPrefs.SetFloat("mouseSen", 1f);
            LoadMouseSen();
        }


        //load difficult
        if (PlayerPrefs.HasKey("difficult"))
        {
            LoadDifficult();
        }
        else
        {
            PlayerPrefs.SetString("difficult", "Normal");
            LoadDifficult();
        }
    }

    public void ChangeMouseSen()
    {
        mouseSen = mouseSenSlider.value;
        SaveMouseSen();
    }

    private void LoadMouseSen()
    {
        mouseSenSlider.value = PlayerPrefs.GetFloat("mouseSen", 1f);
        mouseSen = mouseSenSlider.value;
    }

    private void SaveMouseSen()
    {
        PlayerPrefs.SetFloat("mouseSen", mouseSenSlider.value);
    }

    public void DifficultButton(string difficult)
    {
        ChangeDifficultText(difficult);
        ChangeDifficult(difficult);
    }

    private void ChangeDifficult(string difficult)
    {
        difficultMode = difficult;
        SaveDifficult();
    }

    private void SaveDifficult()
    {
        PlayerPrefs.SetString("difficult", difficultMode);
    }

    private void LoadDifficult()
    {
        difficultMode = PlayerPrefs.GetString("difficult", "Normal");
        ChangeDifficultText(difficultMode);
    }

    private void ChangeDifficultText(string difficult)
    {
        difficultText.text = difficult;
        if (difficult == "Normal")
        {
            difficultText.color = Color.blue;
        }

        if (difficult == "Hard")
        {
            difficultText.color = Color.red;
        }
    }
}
