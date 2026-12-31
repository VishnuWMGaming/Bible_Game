using BibleGame;
using BibleGame.API;
using BibleGame.Data;
using DebugUtils;
using DG.Tweening;
using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    [Header("UI Settings:")]
    [SerializeField] UIButton myProfileButton;

    [SerializeField] UIButton termsConditionButton;
    [SerializeField] UIButton logoutButton;
    [SerializeField] UIButton deleteButton;
    [SerializeField] UIButton homeButton;
    [SerializeField] UIButton languageButton;
    [SerializeField] TMP_Text userName;
    [SerializeField] GameObject disablerPanel;
    [SerializeField] GameObject mSettingsPanel;

    [SerializeField] SetPanel _setPanel;

    [Header("Volume")]
    [SerializeField] Slider bgSlider;
    [SerializeField] Slider sfxSlider;

    [Space]
    [SerializeField] GameObject languageDropPanel;
    public UIScrollDown languageDropdown;
    /// <summary>
    /// Action implemented on enable
    /// </summary>
    private void OnEnable()
    {
        // Clear old options
       // languageDropdown.ClearOptions();

        // Add new language options
        var options = new List<string>
        {
            "English",
            "Spanish",
            "Portuguese",
            "Korean",
            "French",
            "Chinese",
            "Hindi",
            "Swahili",
            "Kreyol"
        };


        mSettingsPanel.transform.DOKill();
        mSettingsPanel.transform.localScale = Vector3.one * 0.65f;
        mSettingsPanel.gameObject.SetActive(true);

        mSettingsPanel.transform.DOScale(Vector3.one, 0.5f)
           .SetEase(Ease.OutBack, 1.5f)
           .SetUpdate(true);

        //languageDropdown.AddOptions(options);

        languageDropdown.SetValue(PlayerPrefs.HasKey("lang") ? PlayerPrefs.GetInt("lang") : 0);
        myProfileButton.mClickAction.AddListener(() => { AudioManager.Instance.PlayButton(); EnablePanel(SetPanelType.myProfile); });
        termsConditionButton.mClickAction.AddListener(() => { AudioManager.Instance.PlayButton(); EnablePanel(SetPanelType.termsCondition); });
        logoutButton.mClickAction.AddListener(() => { AudioManager.Instance.PlayButton(); EnablePanel(SetPanelType.logout); });
        homeButton.mClickAction.AddListener(() => { AudioManager.Instance.PlayButton(); Actions.ChangePanelActions(CanvasType.home); });

        deleteButton.mClickAction.AddListener(() =>
        {
            AudioManager.Instance.PlayButton();
            EnablePanel(SetPanelType.delete);
        });

        languageDropdown.RemoveAllListeners();
        languageDropdown.OnSelected += (int index, string selectedOption) =>
        {
            // LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[languagecode];
            PlayerPrefs.SetInt("lang", index);
            LanguageController.Instance.SetLanguage((Language)index);
        };
       

        if (PlayerPrefs.HasKey("SfxVol"))
        {
            sfxSlider.value = PlayerPrefs.GetFloat("SfxVol");
        }
        else
            sfxSlider.value = 1.0f;


        if (PlayerPrefs.HasKey("BGVol"))
        {
            bgSlider.value = PlayerPrefs.GetFloat("BGVol");
        }
        else
            bgSlider.value = 1.0f;

        sfxSlider?.onValueChanged.AddListener(AudioManager.Instance.ChangeVolSfx);

        bgSlider?.onValueChanged.AddListener(AudioManager.Instance.ChangeVolBG);

        userName.text = AppData.loginData.Name;

        IsUserLoggedIn();
    }

    private void IsUserLoggedIn()
    {
        string token = PlayerPrefs.GetString("AuthorizationToken");
        if (string.IsNullOrEmpty(token))
        {
            myProfileButton.GetButton.interactable = false;
            logoutButton.GetButton.interactable=false;
            deleteButton.GetButton.interactable=false;
            languageButton.GetButton.interactable = false;
            disablerPanel.SetActive(true);
        }
        else
        {
            myProfileButton.GetButton.interactable = true;
            logoutButton.GetButton.interactable = true;
            deleteButton.GetButton.interactable = true;
            languageButton.GetButton.interactable = true;

            languageButton.mClickAction.AddListener(() =>
            {
                languageDropPanel.transform.DOKill();
                languageDropPanel.transform.localScale = Vector3.one * 0.65f;
                languageDropPanel.gameObject.SetActive(true);

                languageDropPanel.transform.DOScale(Vector3.one, 0.5f)
                   .SetEase(Ease.OutBack, 1.5f)
                   .SetUpdate(true);
            });


            disablerPanel.SetActive(false);
        }
    }

    private void OnLanguageChanged(int languagecode)
    {
        // LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[languagecode];
        PlayerPrefs.SetInt("lang", languagecode);
        LanguageController.Instance.SetLanguage((Language)languagecode);
    }
    /// <summary>
    /// Action implemented on disable
    /// </summary>
    private void OnDisable()
    {
        myProfileButton.mClickAction.RemoveAllListeners();
        termsConditionButton.mClickAction.RemoveAllListeners();
        logoutButton.mClickAction.RemoveAllListeners();
        homeButton.mClickAction.RemoveAllListeners();
        languageButton.mClickAction.RemoveAllListeners();

        sfxSlider?.onValueChanged.RemoveAllListeners();

        mSettingsPanel.gameObject.SetActive(false);
    }

    private void EnablePanel(SetPanelType type)
    {
        _setPanel.gameObject.SetActive(true);
        _setPanel.OpenSetPanel(type);


        //this.gameObject.SetActive(false);
    }

}

public enum SetPanelType { myProfile, termsCondition, logout,delete }
