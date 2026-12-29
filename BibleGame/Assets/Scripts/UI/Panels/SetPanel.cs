using BibleGame;
using BibleGame.API;
using DebugUtils;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SetPanel : MonoBehaviour
{
    [Header("UI Settings:")]
    [SerializeField] UIButton backButton;


    [Header("Panels")]
    [SerializeField] GameObject _editPanel;
    [SerializeField] GameObject _termsPanel;
    [SerializeField] GameObject _logoutPanel;
    [SerializeField] GameObject _deletePanel;

    /// <summary>
    /// Action implemented on enable
    /// </summary>
    private void OnEnable()
    {
        backButton.mClickAction.AddListener(() => { AudioManager.Instance.PlayButton(); Actions.ChangePanelActions(CanvasType.setPanel); });

        _editPanel.GetComponent<EditPanel>().CloseAction.AddListener(()=> { AudioManager.Instance.PlayButton(); this.gameObject.SetActive(false); });
        _termsPanel.GetComponent<TermsConditionPanel>().CloseAction.AddListener(() => { AudioManager.Instance.PlayButton(); this.gameObject.SetActive(false); } );
        _logoutPanel.GetComponent<LogoutPanel>().CloseAction.AddListener(() => { AudioManager.Instance.PlayButton(); this.gameObject.SetActive(false); });
        _deletePanel.GetComponent<DeletePanel>().CloseAction.AddListener(() => { AudioManager.Instance.PlayButton(); this.gameObject.SetActive(false); });
    }

    /// <summary>
    /// Action impelemted on disable
    /// </summary>
    private void OnDisable()
    {
        backButton.mClickAction.RemoveAllListeners();
    }


    public void OpenSetPanel(SetPanelType type)
    {
        switch(type)
        {
            case SetPanelType.myProfile:

                _editPanel.transform.DOKill();
                _editPanel.transform.localScale = Vector3.one * 0.65f;
                _editPanel.gameObject.SetActive(true);

                _editPanel.transform.DOScale(Vector3.one, 0.5f)
                   .SetEase(Ease.OutBack, 1.5f)
                   .SetUpdate(true);
             break;

            case SetPanelType.termsCondition:

                _termsPanel.transform.DOKill();
                _termsPanel.transform.localScale = Vector3.one * 0.65f;
                _termsPanel.gameObject.SetActive(true);

                _termsPanel.transform.DOScale(Vector3.one, 0.5f)
                   .SetEase(Ease.OutBack, 1.5f)
                   .SetUpdate(true);

                break;

            case SetPanelType.logout:


                PopUp.Instance.ShowChoice("Are you sure you want to logout your account?", "Yes", "No",
                () =>
                {
                    AudioManager.Instance.PlayButton(); PlayerPrefs.DeleteAll();
                    Actions.ChangePanelActions(CanvasType.splash);

                    //AudioManager.Instance.PlayButton();
                    //_logoutPanel.SetActive(true);
                },
                () =>
                {
                    Actions.ChangePanelActions(CanvasType.setPanel);
                });

                break;

            case SetPanelType.delete: 

                PopUp.Instance.ShowChoice("Are you sure you want to delete your account?", "Yes", "No", 
                () =>
                {
                    ProfileAPI.DeleteProfile((success) =>
                    {
                        PopUp.Instance.EnableLoad(false);

                        if (!success)
                        {
                            Debug.LogError("Delete profile failed !!");
                            return;
                        }

                        DevDebug.Log("Deleted account successfully !!", DebugColor.Green);

                        PlayerPrefs.DeleteAll();

                        gameObject.SetActive(false);
                        Actions.ChangePanelActions(CanvasType.login);
                    });
                },
                () =>
                {
                    Actions.ChangePanelActions(CanvasType.setPanel);
                });

                break;
        };
    }

}
