using BibleGame.Data;
using DebugUtils;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PopUp : MonoBehaviour
{
   static PopUp instance;
   public static PopUp Instance { get { return instance; } }    

   [SerializeField] TMP_Text messageText;

   [SerializeField] PanelPop panel_Portrait;
   [SerializeField] PanelPop panel_Landscape;

   [SerializeField] GameObject loadingPanel_Portrait;
   [SerializeField] GameObject loadingPanel_Landscape;
   [SerializeField] public GameObject redirecting_Panel;

   [SerializeField] Button closeBtn;


    [Header("Choice Panel:")]

    [SerializeField] TMP_Text choiceMessageText;
    [SerializeField] GameObject panel_Choice;
    [SerializeField] UIButton choiceOne;
    [SerializeField] UIButton choiceTwo;


    private void OnEnable()
   {
       if (instance == null)
           instance = this;


   }

   private void Awake()
    {
        if(instance == null)
            instance = this;
    }

    public void EnableLoad(bool enable)
    {
        //loadingPanel.SetActive(enable);

        //loadingPanel_Portrait.SetActive(false);

        // DevDebug.Log($"LoadingP .. {enable}", DebugColor.Brown);
        loadingPanel_Portrait.SetActive(enable);
    }

    public void AnimatePopup(Transform popup, float duration = 0.4f)
    {
        popup.DOKill();
        popup.localScale = Vector3.one * 0.65f;
        popup.gameObject.SetActive(true);

        popup.DOScale(Vector3.one, duration)
            .SetEase(Ease.OutBack, 1.5f)
            .SetUpdate(true);
    }

    public void AnimatePopupClose(Transform popup,
        UnityAction onComplete = null, float duration = 0.2f)
    {
        popup.DOKill();

        popup.DOScale(Vector3.one * 0.65f, duration)
            .SetEase(Ease.InBack)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                popup.gameObject.SetActive(false);
                popup.localScale = Vector3.one;
                onComplete?.Invoke();
            });
    }

    public void ShowMessage(string message, UnityAction closeAction = null,
      MScreenOriatation mScreenOriatation = MScreenOriatation.portrait)
    {
        if (AppData.orientation == null)
            AppData.orientation = MScreenOriatation.portrait;

        panel_Portrait.transform.DOKill();
        panel_Landscape.transform.DOKill();

        panel_Portrait.gameObject.SetActive(false);
        panel_Landscape.gameObject.SetActive(false);

        PanelPop panelPop = mScreenOriatation == MScreenOriatation.portrait
            ? panel_Portrait : panel_Landscape;

        panelPop.messageTxt.text = message;

        AnimatePopup(panelPop.transform);

        if (panelPop.CloseBtn != null)
        {
            panelPop.CloseBtn.interactable = true;
            panelPop.CloseBtn.onClick.RemoveAllListeners();

            panelPop.CloseBtn.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlayButton();

                panelPop.CloseBtn.interactable = false;

                AnimatePopupClose(panelPop.transform, closeAction);
            });
        }
    }

    public void ShowChoice(string message, string choiceOneText,
    string choiceTwoText, UnityAction choiceOneAction,
    UnityAction choiceTwoAction)
    {
        choiceMessageText.text = message;

        choiceOne.mClickAction.RemoveAllListeners();
        choiceTwo.mClickAction.RemoveAllListeners();

        choiceOne.GetComponentInChildren<TMP_Text>().text = choiceOneText;
        choiceTwo.GetComponentInChildren<TMP_Text>().text = choiceTwoText;

        choiceOne.GetButton.interactable = true;
        choiceTwo.GetButton.interactable = true;

        AnimatePopup(panel_Choice.transform);

        choiceOne.mClickAction.AddListener(() =>
        {
            AudioManager.Instance.PlayButton();

            choiceOne.GetButton.interactable = false;
            choiceTwo.GetButton.interactable = false;

            AnimatePopupClose(panel_Choice.transform, choiceOneAction);
        });

        choiceTwo.mClickAction.AddListener(() =>
        {
            AudioManager.Instance.PlayButton();

            choiceOne.GetButton.interactable = false;
            choiceTwo.GetButton.interactable = false;

            AnimatePopupClose(panel_Choice.transform, choiceTwoAction);
        });
    }

}
